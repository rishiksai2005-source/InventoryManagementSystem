using InventoryManagement.Data;
using InventoryManagement.Models;
using Microsoft.AspNetCore.Mvc;

namespace InventoryManagement.Controllers;

public class AccountController : Controller
{
    private readonly UserRepository _userRepo;

    public AccountController(UserRepository userRepo) => _userRepo = userRepo;

    private string? CurrentUser  => HttpContext.Session.GetString("Username");
    private string? CurrentRole  => HttpContext.Session.GetString("Role");
    private bool    IsLoggedIn   => CurrentUser != null;
    private bool    IsAdmin      => CurrentRole == "Admin";

    // ── Login ─────────────────────────────────────────────────────────────────
    [HttpGet]
    public IActionResult Login()
    {
        if (IsLoggedIn) return RedirectToAction("Index", "Dashboard");
        return View();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Login(LoginViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var user = _userRepo.Authenticate(model.Username, model.Password);
        if (user == null)
        {
            ModelState.AddModelError(string.Empty, "Invalid username or password.");
            return View(model);
        }

        HttpContext.Session.SetString("Username", user.Username);
        HttpContext.Session.SetString("Role",     user.Role);
        return RedirectToAction("Index", "Dashboard");
    }

    // ── Logout ────────────────────────────────────────────────────────────────
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Login");
    }

    // ── Edit Profile (change username + security question) ────────────────────
    [HttpGet]
    public IActionResult EditProfile()
    {
        if (!IsLoggedIn) return RedirectToAction("Login");

        var user = _userRepo.GetByUsername(CurrentUser!);
        return View(new EditProfileViewModel
        {
            NewUsername      = user?.Username      ?? CurrentUser!,
            SecurityQuestion = user?.SecurityQuestion,
            SecurityAnswer   = ""
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult EditProfile(EditProfileViewModel model)
    {
        if (!IsLoggedIn) return RedirectToAction("Login");
        if (!ModelState.IsValid) return View(model);

        var currentUsername = CurrentUser!;
        bool usernameChanged = model.NewUsername != currentUsername;

        // Change username if different
        if (usernameChanged)
        {
            var (ok, msg) = _userRepo.ChangeUsername(
                currentUsername, model.NewUsername, model.CurrentPassword);
            if (!ok) { ModelState.AddModelError(string.Empty, msg); return View(model); }

            // Update session
            HttpContext.Session.SetString("Username", model.NewUsername);
            currentUsername = model.NewUsername;
        }

        // Update security question if provided
        if (!string.IsNullOrWhiteSpace(model.SecurityQuestion) &&
            !string.IsNullOrWhiteSpace(model.SecurityAnswer))
        {
            _userRepo.UpdateSecurityQuestion(
                currentUsername, model.SecurityQuestion, model.SecurityAnswer);
        }

        TempData["Success"] = "Profile updated successfully.";
        return RedirectToAction("EditProfile");
    }

    // ── Change Password ───────────────────────────────────────────────────────
    [HttpGet]
    public IActionResult ChangePassword()
    {
        if (!IsLoggedIn) return RedirectToAction("Login");
        return View(new ChangePasswordViewModel());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult ChangePassword(ChangePasswordViewModel model)
    {
        if (!IsLoggedIn) return RedirectToAction("Login");
        if (!ModelState.IsValid) return View(model);

        var (success, message) = _userRepo.ChangePassword(
            CurrentUser!, model.CurrentPassword, model.NewPassword);

        if (!success) { ModelState.AddModelError(string.Empty, message); return View(model); }

        TempData["Success"] = message;
        return RedirectToAction("Index", "Dashboard");
    }

    // ── User Management (Admin only) ──────────────────────────────────────────
    public IActionResult ManageUsers()
    {
        if (!IsLoggedIn) return RedirectToAction("Login");
        if (!IsAdmin)    { TempData["Error"] = "Admin access required."; return RedirectToAction("Index", "Dashboard"); }

        var users = _userRepo.GetAll();
        return View(users);
    }

    [HttpGet]
    public IActionResult CreateUser()
    {
        if (!IsLoggedIn || !IsAdmin) return RedirectToAction("Login");
        return View(new CreateUserViewModel());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult CreateUser(CreateUserViewModel model)
    {
        if (!IsLoggedIn || !IsAdmin) return RedirectToAction("Login");
        if (!ModelState.IsValid) return View(model);

        var (success, message) = _userRepo.CreateUser(model);
        if (!success) { ModelState.AddModelError(string.Empty, message); return View(model); }

        TempData["Success"] = message;
        return RedirectToAction("ManageUsers");
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult DeleteUser(int id)
    {
        if (!IsLoggedIn || !IsAdmin) return RedirectToAction("Login");

        var (success, message) = _userRepo.DeleteUser(id, CurrentUser!);
        if (success) TempData["Success"] = message;
        else         TempData["Error"]   = message;

        return RedirectToAction("ManageUsers");
    }

    // ── Forgot Password ───────────────────────────────────────────────────────
    [HttpGet]
    public IActionResult ForgotPassword() => View(new ForgotPasswordStep1ViewModel());

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult ForgotPassword(ForgotPasswordStep1ViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var (found, question) = _userRepo.GetSecurityQuestion(model.Username);
        if (!found)
        {
            ModelState.AddModelError(string.Empty, "Username not found or no security question set.");
            return View(model);
        }

        return RedirectToAction("ForgotPasswordAnswer",
            new { username = model.Username, question });
    }

    [HttpGet]
    public IActionResult ForgotPasswordAnswer(string username, string question)
        => View(new ForgotPasswordStep2ViewModel
            { Username = username, SecurityQuestion = question });

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult ForgotPasswordAnswer(ForgotPasswordStep2ViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        if (!_userRepo.VerifySecurityAnswer(model.Username, model.SecurityAnswer))
        {
            ModelState.AddModelError(string.Empty, "Incorrect answer. Please try again.");
            return View(model);
        }

        var token = Convert.ToBase64String(
            System.Text.Encoding.UTF8.GetBytes($"{model.Username}:{DateTime.UtcNow.Ticks}"));

        HttpContext.Session.SetString("ResetToken",    token);
        HttpContext.Session.SetString("ResetUsername", model.Username);

        return RedirectToAction("ResetPassword", new { token });
    }

    [HttpGet]
    public IActionResult ResetPassword(string token)
    {
        if (HttpContext.Session.GetString("ResetToken") != token)
            return RedirectToAction("ForgotPassword");

        return View(new ForgotPasswordStep3ViewModel
        {
            Username = HttpContext.Session.GetString("ResetUsername")!,
            Token    = token
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult ResetPassword(ForgotPasswordStep3ViewModel model)
    {
        if (HttpContext.Session.GetString("ResetToken") != model.Token)
            return RedirectToAction("ForgotPassword");

        if (!ModelState.IsValid) return View(model);

        _userRepo.ResetPassword(model.Username, model.NewPassword);
        HttpContext.Session.Remove("ResetToken");
        HttpContext.Session.Remove("ResetUsername");

        TempData["Success"] = "Password reset successfully. Please sign in.";
        return RedirectToAction("Login");
    }
}
