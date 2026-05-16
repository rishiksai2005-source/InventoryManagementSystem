using InventoryManagement.Data;
using InventoryManagement.Models;
using Microsoft.AspNetCore.Mvc;

namespace InventoryManagement.Controllers.Api;

[ApiController]
[Route("api/stock")]
public class StockApiController : ControllerBase
{
    private readonly StockTransactionRepository _repo;

    public StockApiController(StockTransactionRepository repo)
    {
        _repo = repo;
    }

    // GET api/stock
    [HttpGet]
    public IActionResult GetAll([FromQuery] int? productId, [FromQuery] string? type)
        => Ok(_repo.GetAll(productId, type));

    // GET api/stock/5
    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var tx = _repo.GetById(id);
        if (tx == null) return NotFound(new { message = $"Transaction {id} not found." });
        return Ok(tx);
    }

    // POST api/stock
    [HttpPost]
    public IActionResult Create([FromBody] StockTransaction tx)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var (success, message) = _repo.AddTransaction(tx);
        if (!success) return BadRequest(new { message });

        return Ok(new { message });
    }
}
