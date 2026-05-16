using InventoryManagement.Data;
using InventoryManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace InventoryManagement.Controllers;

public class ProductController : Controller
{
    private readonly ProductRepository  _productRepo;
    private readonly SupplierRepository _supplierRepo;

    public ProductController(ProductRepository productRepo, SupplierRepository supplierRepo)
    {
        _productRepo  = productRepo;
        _supplierRepo = supplierRepo;
    }

    // GET /Product
    public IActionResult Index(string? search, string? category)
    {
        if (HttpContext.Session.GetString("Username") == null)
            return RedirectToAction("Login", "Account");

        var products   = _productRepo.GetAll(search, category);
        var categories = _productRepo.GetCategories();

        ViewBag.Search     = search;
        ViewBag.Category   = category;
        ViewBag.Categories = new SelectList(categories.Select(c => new { Value = c, Text = c }), "Value", "Text", category);

        return View(products);
    }

    // GET /Product/Details/5
    public IActionResult Details(int id)
    {
        if (HttpContext.Session.GetString("Username") == null)
            return RedirectToAction("Login", "Account");

        var product = _productRepo.GetById(id);
        if (product == null) return NotFound();

        return View(product);
    }

    // GET /Product/Create
    public IActionResult Create()
    {
        if (HttpContext.Session.GetString("Username") == null)
            return RedirectToAction("Login", "Account");

        PopulateSupplierDropdown();
        return View(new Product());
    }

    // POST /Product/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Product product)
    {
        if (!ModelState.IsValid)
        {
            PopulateSupplierDropdown();
            return View(product);
        }

        _productRepo.Create(product);
        TempData["Success"] = "Product created successfully.";
        return RedirectToAction(nameof(Index));
    }

    // GET /Product/Edit/5
    public IActionResult Edit(int id)
    {
        if (HttpContext.Session.GetString("Username") == null)
            return RedirectToAction("Login", "Account");

        var product = _productRepo.GetById(id);
        if (product == null) return NotFound();

        PopulateSupplierDropdown(product.SupplierId);
        return View(product);
    }

    // POST /Product/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, Product product)
    {
        if (id != product.ProductId) return BadRequest();

        if (!ModelState.IsValid)
        {
            PopulateSupplierDropdown(product.SupplierId);
            return View(product);
        }

        _productRepo.Update(product);
        TempData["Success"] = "Product updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    // POST /Product/Delete/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        _productRepo.Delete(id);
        TempData["Success"] = "Product deleted.";
        return RedirectToAction(nameof(Index));
    }

    // ── Helpers ───────────────────────────────────────────────────────────────
    private void PopulateSupplierDropdown(int? selectedId = null)
    {
        var suppliers = _supplierRepo.GetActiveList();
        ViewBag.Suppliers = new SelectList(suppliers, "SupplierId", "Name", selectedId);
    }
}
