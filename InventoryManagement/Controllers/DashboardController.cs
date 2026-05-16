using InventoryManagement.Data;
using Microsoft.AspNetCore.Mvc;

namespace InventoryManagement.Controllers;

public class DashboardController : Controller
{
    private readonly DashboardRepository _dashRepo;

    public DashboardController(DashboardRepository dashRepo)
    {
        _dashRepo = dashRepo;
    }

    // GET /Dashboard
    public IActionResult Index()
    {
        if (HttpContext.Session.GetString("Username") == null)
            return RedirectToAction("Login", "Account");

        var vm = _dashRepo.GetStats();
        return View(vm);
    }
}
