using InventoryManagement.Data;
using InventoryManagement.Models;
using Microsoft.AspNetCore.Mvc;

namespace InventoryManagement.Controllers.Api;

[ApiController]
[Route("api/suppliers")]
public class SuppliersApiController : ControllerBase
{
    private readonly SupplierRepository _repo;

    public SuppliersApiController(SupplierRepository repo)
    {
        _repo = repo;
    }

    // GET api/suppliers
    [HttpGet]
    public IActionResult GetAll([FromQuery] string? search)
        => Ok(_repo.GetAll(search));

    // GET api/suppliers/5
    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var supplier = _repo.GetById(id);
        if (supplier == null) return NotFound(new { message = $"Supplier {id} not found." });
        return Ok(supplier);
    }

    // POST api/suppliers
    [HttpPost]
    public IActionResult Create([FromBody] Supplier supplier)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var newId = _repo.Create(supplier);
        supplier.SupplierId = newId;
        return CreatedAtAction(nameof(GetById), new { id = newId }, supplier);
    }

    // PUT api/suppliers/5
    [HttpPut("{id:int}")]
    public IActionResult Update(int id, [FromBody] Supplier supplier)
    {
        if (id != supplier.SupplierId) return BadRequest(new { message = "ID mismatch." });
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var updated = _repo.Update(supplier);
        if (!updated) return NotFound(new { message = $"Supplier {id} not found." });

        return Ok(supplier);
    }

    // DELETE api/suppliers/5
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var deleted = _repo.Delete(id);
        if (!deleted) return NotFound(new { message = $"Supplier {id} not found." });

        return Ok(new { message = "Supplier deleted." });
    }
}
