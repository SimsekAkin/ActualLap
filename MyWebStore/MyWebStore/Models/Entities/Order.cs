using System.ComponentModel.DataAnnotations;

namespace MyWebStore.Models.Entities;

/// <summary>
/// Represents an order header containing customer/address metadata and total amount.
/// </summary>
public class Order
{
    public int Id { get; set; } // Primary key.
    [Required]
    public DateTime OrderDate { get; set; } // Order creation timestamp.
    [Required]
    public int UserId { get; set; } // FK to User.
    [Required]
    [StringLength(200)]
    public string ShippingAddress { get; set; } = string.Empty; // Delivery address snapshot for this order.
    //  if provided by user during checkout, otherwise can be copied from user's profile address.
    
    [Required]
    public decimal Total { get; set; } // Aggregated total amount of all order lines.

    public User User { get; set; } = null!; // Customer navigation.
    public ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>(); // Line items for this order.
}

