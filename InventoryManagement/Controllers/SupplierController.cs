using InventoryManagement.Data;
using InventoryManagement.Models;
using Microsoft.AspNetCore.Mvc;

namespace InventoryManagement.Controllers;

public class SupplierController : Controller
{
    private readonly SupplierRepository _supplierRepo;

    public SupplierController(SupplierRepository supplierRepo)
    {
        _supplierRepo = supplierRepo;
    }

    // GET /Supplier
    public IActionResult Index(string? search)
    {
        if (HttpContext.Session.GetString("Username") == null)
            return RedirectToAction("Login", "Account");

        ViewBag.Search = search;
        return View(_supplierRepo.GetAll(search));
    }

    // GET /Supplier/Details/5
    public IActionResult Details(int id)
    {
        if (HttpContext.Session.GetString("Username") == null)
            return RedirectToAction("Login", "Account");

        var supplier = _supplierRepo.GetById(id);
        if (supplier == null) return NotFound();

        return View(supplier);
    }

    // GET /Supplier/Create
    public IActionResult Create()
    {
        if (HttpContext.Session.GetString("Username") == null)
            return RedirectToAction("Login", "Account");

        return View(new Supplier());
    }

    // POST /Supplier/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Supplier supplier)
    {
        if (!ModelState.IsValid)
            return View(supplier);

        _supplierRepo.Create(supplier);
        TempData["Success"] = "Supplier added successfully.";
        return RedirectToAction(nameof(Index));
    }

    // GET /Supplier/Edit/5
    public IActionResult Edit(int id)
    {
        if (HttpContext.Session.GetString("Username") == null)
            return RedirectToAction("Login", "Account");

        var supplier = _supplierRepo.GetById(id);
        if (supplier == null) return NotFound();

        return View(supplier);
    }

    // POST /Supplier/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, Supplier supplier)
    {
        if (id != supplier.SupplierId) return BadRequest();

        if (!ModelState.IsValid)
            return View(supplier);

        _supplierRepo.Update(supplier);
        TempData["Success"] = "Supplier updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    // POST /Supplier/Delete/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        _supplierRepo.Delete(id);
        TempData["Success"] = "Supplier removed.";
        return RedirectToAction(nameof(Index));
    }
}
