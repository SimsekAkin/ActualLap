namespace MyWebStore.Models.ViewModel;

/// <summary>
/// Represents one line item in the cart/invoice UI.
/// This is a view-model (not a database entity) used for display and session storage.
/// </summary>
public class CartItem
{
    public int ProductId { get; set; } // Product primary key used for cart operations (increase/decrease/remove).
    public string Name { get; set; } = string.Empty; // Product display name shown in cart/invoice tables.
    public decimal Price { get; set; } // Unit price captured for cart and line-total calculations.
    public string? ImageUrl { get; set; } // Optional image path or URL for product.
    public int Quantity { get; set; } // Number of units selected by the customer.
}
