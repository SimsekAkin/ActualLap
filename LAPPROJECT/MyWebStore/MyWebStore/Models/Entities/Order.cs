using System.ComponentModel.DataAnnotations;

namespace MyWebStore.Models.Entities;

/// <summary>
/// The Order class represents an order in the web store. 
/// It contains properties for the order ID, product ID, order date, and total amount. 
/// It also has navigation properties for the user who placed the order and the order details associated with the order.
/// </summary>
public class Order
{
    public int Id { get; set; }
    [Required]
    public DateTime OrderDate { get; set; }
    [Required]
    public int UserId { get; set; }
    [Required]
    public decimal Total { get; set; }

    // Navigation properties
    public User User { get; set; } = null!;
    public ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
}

/*
/// <summary>
/// The Order2 class is an alternative representation of an order in the web store. 
/// It contains properties for the order ID, order date, user ID, total amount
/// if i dont use order details, then i can use this class to represent the order and the products associated with the order in a single table.
/// </summary>
public class Order2
{
    public int Id { get; set; }
    [Required]
    public DateTime OrderDate { get; set; }
    [Required]
    public int UserId { get; set; }
    [Required]
    public decimal Total { get; set; }

    // Navigation properties
    public User User { get; set; } = new User();
    public ICollection<Product> Products { get; set; } = new List<Product>(); 
}*/
