using System.ComponentModel.DataAnnotations;

namespace MyWebStore.Models.Entities;

/// <summary>
/// The OrderDetail class represents the details of an order in the web store. 
/// It contains properties for the order ID, product ID, quantity, and unit price. It also has navigation properties for the order and the product associated with the order detail.
/// </summary>
public class OrderDetail
{
    public int Id { get; set; }
    [Required]
    public int OrderId { get; set; }
    [Required]
    public int ProductId { get; set; }
    [Required]
    public int Quantity { get; set; }

    // Navigation properties
    public Order Order { get; set; }= null!;
    public Product Product { get; set; }= null!;
}