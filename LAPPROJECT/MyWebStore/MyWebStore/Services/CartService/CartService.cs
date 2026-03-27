using MyWebStore.Models;
using MyWebStore.Repositories.ProductRepo;
using MyWebStore.Extensions;

namespace MyWebStore.Services.CartService;

/// <summary>
/// The CartService class implements the ICartService interface and provides methods for managing the shopping cart functionality in the application.
/// </summary>
public class CartService : ICartService
  {
    private const string CartSessionKey = "Cart";
    private readonly IProductRepository _productRepository;
    private readonly IHttpContextAccessor _httpContextAccessor;
    
        public CartService(IProductRepository productRepository, IHttpContextAccessor httpContextAccessor)
        {
            _productRepository = productRepository;
            _httpContextAccessor = httpContextAccessor;
        }

    // The AddToCartAsync method takes a product ID as input, retrieves the corresponding product from the repository, 
    // and adds it to the cart stored in the session. If the product is already in the cart, it increments the quantity. Finally, it saves the updated cart back to the session.
    public async Task AddToCartAsync(int productId)
    {
        Product? productToAdd= await _productRepository.GetProductByIdAsync(productId);
        if (productToAdd == null)        {
            throw new ArgumentException($"Product with ID {productId} not found.");
        }
        
        List<CartItem> cart = GetCartItemsFromSession();
        CartItem? existingItem = cart.FirstOrDefault(item => item.ProductId == productId);

        if (existingItem==null)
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
        else
        {
            existingItem.Quantity++;
        }
        SaveCartItemsToSession(cart);
    }

    // The RemoveFromCart method takes a product ID as input, retrieves the current cart from the session, and 
    // removes the corresponding item from the cart if it exists. Finally, it saves the updated cart back to the session.
    public void RemoveFromCart(int productId)
    {
        List<CartItem> cart = GetCartItemsFromSession();
        CartItem? itemToRemove = cart.FirstOrDefault(item => item.ProductId == productId);
        if (itemToRemove != null)
        {
            cart.Remove(itemToRemove);
            SaveCartItemsToSession(cart);
        }
    }

    // The GetCartItems method retrieves the current list of cart items from the session. If there are no items in the session, it returns an empty list.
    public List<CartItem> GetCartItems()
    {
        return GetCartItemsFromSession();
    }

    // The IncreaseQuantity method increases quantity of a specific item in the cart.
    public bool IncreaseQuantity(int productId)
    {
        List<CartItem> cart= GetCartItemsFromSession();
        CartItem? item= cart.FirstOrDefault(i=>i.ProductId == productId);
        if (item != null)        {
            item.Quantity++;
            SaveCartItemsToSession(cart);
            return true;
        }
        return false;
    }

    // The DecreaseQuantityAsync method decreases the quantity of a specific item in the cart. If the quantity is greater than 1, 
    // it decrements the quantity; otherwise, it removes the item from the cart. Finally, it saves the updated cart back to the session.
    public bool DecreaseQuantity(int productId)
    {
          List<CartItem> cart= GetCartItemsFromSession();
        CartItem? item= cart.FirstOrDefault(i=>i.ProductId == productId);
        if (item != null)        
        {
            if(item.Quantity > 1)
            {
                item.Quantity--;  
            } 
            else
            {
                cart.Remove(item);
            }
             SaveCartItemsToSession(cart);
             return true;
        }
        return false;
    }

    // The ClearCart method clears all items from the cart by saving an empty list of cart items to the session.
    public void ClearCart()
    {
        SaveCartItemsToSession(new List<CartItem>());
    }

    // This method retrieves the current list of cart items from the session. 
    private List<CartItem> GetCartItemsFromSession()
    {
        return _httpContextAccessor.HttpContext?.Session.GetObject<List<CartItem>>(CartSessionKey) ?? new List<CartItem>();
    }

    // This method saves the provided list of cart items to the session. 
    private void SaveCartItemsToSession(List<CartItem> cart)
    {
        _httpContextAccessor.HttpContext?.Session.SetObject(CartSessionKey, cart);
    }
    
}