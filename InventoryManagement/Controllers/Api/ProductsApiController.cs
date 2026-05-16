using InventoryManagement.Data;
using InventoryManagement.Models;
using Microsoft.AspNetCore.Mvc;

namespace InventoryManagement.Controllers.Api;

[ApiController]
[Route("api/products")]
public class ProductsApiController : ControllerBase
{
    private readonly ProductRepository _repo;

    public ProductsApiController(ProductRepository repo)
    {
        _repo = repo;
    }

    // GET api/products
    [HttpGet]
    public IActionResult GetAll([FromQuery] string? search, [FromQuery] string? category)
    {
        var products = _repo.GetAll(search, category);
        return Ok(products);
    }

    // GET api/products/5
    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var product = _repo.GetById(id);
        if (product == null) return NotFound(new { message = $"Product {id} not found." });
        return Ok(product);
    }

    // POST api/products
    [HttpPost]
    public IActionResult Create([FromBody] Product product)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var newId = _repo.Create(product);
        product.ProductId = newId;
        return CreatedAtAction(nameof(GetById), new { id = newId }, product);
    }

    // PUT api/products/5
    [HttpPut("{id:int}")]
    public IActionResult Update(int id, [FromBody] Product product)
    {
        if (id != product.ProductId)
            return BadRequest(new { message = "ID mismatch." });

        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var updated = _repo.Update(product);
        if (!updated) return NotFound(new { message = $"Product {id} not found." });

        return Ok(product);
    }

    // DELETE api/products/5
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var deleted = _repo.Delete(id);
        if (!deleted) return NotFound(new { message = $"Product {id} not found." });

        return Ok(new { message = "Product deleted." });
    }
}
