using System.ComponentModel.DataAnnotations;

namespace MyWebStore.Models.Entities;

/// <summary>
/// Represents one line item in an order (product + quantity).
/// </summary>
public class OrderDetail
{
    public int Id { get; set; } // Primary key.
    [Required]
    public int OrderId { get; set; } // FK to Order.
    [Required]
    public int ProductId { get; set; } // FK to Product.
    [Required]
    public int Quantity { get; set; } // Number of units purchased for this product.

    public Order Order { get; set; }= null!; // Parent order navigation.
    public Product Product { get; set; }= null!; // Product navigation.
}