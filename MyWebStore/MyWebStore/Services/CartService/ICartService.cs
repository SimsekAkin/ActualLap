using MyWebStore.Models;

namespace MyWebStore.Services.CartService;

/// <summary>
/// Defines session-based shopping cart operations.
/// </summary>
public interface ICartService
{
    /// <summary>Adds one unit of the given product to the cart. Returns false when the product does not exist.</summary>
    Task<bool> AddToCartAsync(int productId);

    /// <summary>Removes the given product line from the cart.</summary>
    void RemoveFromCart(int productId);

    /// <summary>Returns all current cart lines from session storage.</summary>
    List<CartItem> GetCartItems();

    /// <summary>Increases quantity for a product line; returns false when line is missing.</summary>
    bool IncreaseQuantity(int productId);

    /// <summary>Decreases quantity for a product line; removes line when quantity reaches zero.</summary>
    bool DecreaseQuantity(int productId);

    /// <summary>Clears the entire cart.</summary>
    void ClearCart();
}