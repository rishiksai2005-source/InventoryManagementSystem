using System.ComponentModel.DataAnnotations;

namespace InventoryManagement.Models;

public class User
{
    public int UserId { get; set; }

    [Required]
    [StringLength(100)]
    public string Username { get; set; } = string.Empty;

    [Required]
    [StringLength(256)]
    public string PasswordHash { get; set; } = string.Empty;

    public string Role { get; set; } = "Staff";

    public DateTime CreatedAt { get; set; }

    public string? SecurityQuestion { get; set; }
    public string? SecurityAnswer   { get; set; }
}

// ── Login ─────────────────────────────────────────────────────────────────────
public class LoginViewModel
{
    [Required(ErrorMessage = "Username is required.")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is required.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;
}

// ── Change Password ───────────────────────────────────────────────────────────
public class ChangePasswordViewModel
{
    [Required(ErrorMessage = "Current password is required.")]
    [DataType(DataType.Password)]
    public string CurrentPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "New password is required.")]
    [MinLength(6, ErrorMessage = "Password must be at least 6 characters.")]
    [DataType(DataType.Password)]
    public string NewPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please confirm your new password.")]
    [DataType(DataType.Password)]
    [Compare("NewPassword", ErrorMessage = "Passwords do not match.")]
    public string ConfirmPassword { get; set; } = string.Empty;
}

// ── Edit Profile (change username + security question) ────────────────────────
public class EditProfileViewModel
{
    [Required(ErrorMessage = "Username is required.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Username must be 3–100 characters.")]
    public string NewUsername { get; set; } = string.Empty;

    public string? SecurityQuestion { get; set; }

    [StringLength(200)]
    public string? SecurityAnswer { get; set; }

    // For verification
    [Required(ErrorMessage = "Enter your current password to save changes.")]
    [DataType(DataType.Password)]
    public string CurrentPassword { get; set; } = string.Empty;
}

// ── Admin: Create User ────────────────────────────────────────────────────────
public class CreateUserViewModel
{
    [Required(ErrorMessage = "Username is required.")]
    [StringLength(100, MinimumLength = 3)]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is required.")]
    [MinLength(6, ErrorMessage = "Password must be at least 6 characters.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [Required]
    public string Role { get; set; } = "Staff";

    public string? SecurityQuestion { get; set; }
    public string? SecurityAnswer   { get; set; }
}

// ── Forgot Password Steps ─────────────────────────────────────────────────────
public class ForgotPasswordStep1ViewModel
{
    [Required(ErrorMessage = "Username is required.")]
    public string Username { get; set; } = string.Empty;
}

public class ForgotPasswordStep2ViewModel
{
    public string Username         { get; set; } = string.Empty;
    public string SecurityQuestion { get; set; } = string.Empty;

    [Required(ErrorMessage = "Answer is required.")]
    public string SecurityAnswer { get; set; } = string.Empty;
}

public class ForgotPasswordStep3ViewModel
{
    public string Username { get; set; } = string.Empty;
    public string Token    { get; set; } = string.Empty;

    [Required(ErrorMessage = "New password is required.")]
    [MinLength(6, ErrorMessage = "Password must be at least 6 characters.")]
    [DataType(DataType.Password)]
    public string NewPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please confirm your new password.")]
    [DataType(DataType.Password)]
    [Compare("NewPassword", ErrorMessage = "Passwords do not match.")]
    public string ConfirmPassword { get; set; } = string.Empty;
}
