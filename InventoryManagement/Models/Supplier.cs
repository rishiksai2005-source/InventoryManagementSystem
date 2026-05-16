using System.ComponentModel.DataAnnotations;

namespace InventoryManagement.Models;

public class Supplier
{
    public int SupplierId { get; set; }

    [Required(ErrorMessage = "Supplier name is required.")]
    [StringLength(150)]
    public string Name { get; set; } = string.Empty;

    [StringLength(100)]
    public string? ContactPerson { get; set; }

    [EmailAddress(ErrorMessage = "Invalid email address.")]
    [StringLength(150)]
    public string? Email { get; set; }

    [Phone(ErrorMessage = "Invalid phone number.")]
    [StringLength(20)]
    public string? Phone { get; set; }

    [StringLength(300)]
    public string? Address { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; }

    // Count of products linked to this supplier (for display)
    public int ProductCount { get; set; }
}
