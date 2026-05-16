using System.ComponentModel.DataAnnotations;

namespace InventoryManagement.Models;

public class StockTransaction
{
    public int TransactionId { get; set; }

    [Required(ErrorMessage = "Product is required.")]
    public int ProductId { get; set; }

    // Display only
    public string? ProductName { get; set; }
    public string? SKU { get; set; }

    [Required(ErrorMessage = "Transaction type is required.")]
    public string TransactionType { get; set; } = "IN";   // "IN" or "OUT"

    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1.")]
    public int Quantity { get; set; }

    [StringLength(300)]
    public string? Remarks { get; set; }

    public DateTime TransactionDate { get; set; }

    public string? CreatedBy { get; set; }
}
