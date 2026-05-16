using InventoryManagement.Data;
using InventoryManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace InventoryManagement.Controllers;

public class StockController : Controller
{
    private readonly StockTransactionRepository _stockRepo;
    private readonly ProductRepository          _productRepo;

    public StockController(StockTransactionRepository stockRepo, ProductRepository productRepo)
    {
        _stockRepo   = stockRepo;
        _productRepo = productRepo;
    }

    // GET /Stock
    public IActionResult Index(int? productId, string? type)
    {
        if (HttpContext.Session.GetString("Username") == null)
            return RedirectToAction("Login", "Account");

        var transactions = _stockRepo.GetAll(productId, type);
        PopulateProductDropdown(productId);
        ViewBag.Type = type;

        return View(transactions);
    }

    // GET /Stock/Create
    public IActionResult Create()
    {
        if (HttpContext.Session.GetString("Username") == null)
            return RedirectToAction("Login", "Account");

        PopulateProductDropdown();
        return View(new StockTransaction { TransactionType = "IN" });
    }

    // POST /Stock/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(StockTransaction tx)
    {
        if (!ModelState.IsValid)
        {
            PopulateProductDropdown(tx.ProductId);
            return View(tx);
        }

        tx.CreatedBy = HttpContext.Session.GetString("Username");

        var (success, message) = _stockRepo.AddTransaction(tx);
        if (!success)
        {
            ModelState.AddModelError(string.Empty, message);
            PopulateProductDropdown(tx.ProductId);
            return View(tx);
        }

        TempData["Success"] = message;
        return RedirectToAction(nameof(Index));
    }

    // GET /Stock/Details/5
    public IActionResult Details(int id)
    {
        if (HttpContext.Session.GetString("Username") == null)
            return RedirectToAction("Login", "Account");

        var tx = _stockRepo.GetById(id);
        if (tx == null) return NotFound();

        return View(tx);
    }

    // ── Helpers ───────────────────────────────────────────────────────────────
    private void PopulateProductDropdown(int? selectedId = null)
    {
        var products = _productRepo.GetAll();
        ViewBag.Products = new SelectList(products, "ProductId", "Name", selectedId);
    }
}
