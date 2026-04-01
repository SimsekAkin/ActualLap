using MyWebStore.Models;
using MyWebStore.Repositories.ProductRepo;
using MyWebStore.Extensions;

namespace MyWebStore.Services.CartService;

/// <summary>
/// Session-backed implementation of <see cref="ICartService"/>.
/// Stores cart lines as JSON under the "Cart" session key.
/// </summary>
public class CartService : ICartService
{
    private const string CartSessionKey = "Cart"; // Session storage key for serialized cart data.
    private readonly IProductRepository _productRepository; // Product lookup source for add-to-cart.
    private readonly IHttpContextAccessor _httpContextAccessor; // Gives access to HttpContext.Session.

    public CartService(IProductRepository productRepository, IHttpContextAccessor httpContextAccessor)
    {
        _productRepository = productRepository;
        _httpContextAccessor = httpContextAccessor;
    }

    // Adds one unit of a product to cart. Creates a line if missing, otherwise increments quantity.
    // Returns false when product ID is invalid/missing.
    public async Task<bool> AddToCartAsync(int productId)
    {
        Product? productToAdd = await _productRepository.GetProductByIdAsync(productId); // Validate product exists.
        if (productToAdd == null)
        {
            return false; // Business case: missing product should be handled with a friendly message.
        }

        List<CartItem> cart = GetCartItemsFromSession();// Load current cart lines from session (empty list when missing).
        CartItem? existingItem = cart.FirstOrDefault(item => item.ProductId == productId);// Check if the product is already in the cart.

        if (existingItem == null)// if there is no existing line for the product, we create a new cart item and add it to the cart list.
        {
            cart.Add(new CartItem
            {
                ProductId = productToAdd.Id,
                Name = productToAdd.Name,
                Price = productToAdd.Price,
                ImageUrl = productToAdd.ImageUrl,
                Quantity = 1
            });
        }
        else// if the product is already in the cart, we increment its quantity.
        {
            existingItem.Quantity++;
        }

        SaveCartItemsToSession(cart);// Save the updated cart back to session storage.
        return true;
    }

    // Removes an entire line item from cart.
    public void RemoveFromCart(int productId)
    {
        List<CartItem> cart = GetCartItemsFromSession();// Load current cart lines from session.
        CartItem? itemToRemove = cart.FirstOrDefault(item => item.ProductId == productId);// Find the line item for the given product ID.
        if (itemToRemove != null)//if there is a line item for the product, we remove it from the cart list and save the updated cart back to session.
        {
            cart.Remove(itemToRemove);
            SaveCartItemsToSession(cart);// Save the updated cart back to session storage.
        }
    }

    // Returns current cart lines.
    public List<CartItem> GetCartItems()
    {
        return GetCartItemsFromSession();// Load current cart lines from session.
    }

    // Increases quantity for a product line; returns false when line does not exist.
    public bool IncreaseQuantity(int productId)
    {
        List<CartItem> cart = GetCartItemsFromSession();// Load current cart lines from session.
        CartItem? item = cart.FirstOrDefault(i => i.ProductId == productId);// Find the line item for the given product ID.
        if (item != null)
        {
            item.Quantity++;
            SaveCartItemsToSession(cart);// Save the updated cart back to session storage.
            return true;
        }
        return false;
    }

    // Decreases quantity or removes the line when quantity reaches 1.
    public bool DecreaseQuantity(int productId)
    {
        List<CartItem> cart = GetCartItemsFromSession();// Load current cart lines from session.
        CartItem? item = cart.FirstOrDefault(i => i.ProductId == productId);// Find the line item for the given product ID.
        if (item != null)
        {
            if (item.Quantity > 1)
            {
                item.Quantity--;
            }
            else// If quantity is 1, we remove the line item from the cart.
            {
                cart.Remove(item);
            }

            SaveCartItemsToSession(cart);// Save the updated cart back to session storage.
            return true;
        }

        return false;
    }

    // Clears all cart lines.
    public void ClearCart()
    {
        SaveCartItemsToSession(new List<CartItem>());// Save an empty cart to session storage, effectively clearing it.
    }

    // Reads cart JSON from session and deserializes it; returns empty list when missing.
    private List<CartItem> GetCartItemsFromSession()
    {
        return _httpContextAccessor.HttpContext?.Session.GetObject<List<CartItem>>(CartSessionKey) ?? new List<CartItem>();
    }

    // Serializes and writes current cart lines to session.
    private void SaveCartItemsToSession(List<CartItem> cart)
    {
        _httpContextAccessor.HttpContext?.Session.SetObject(CartSessionKey, cart);
    }

}