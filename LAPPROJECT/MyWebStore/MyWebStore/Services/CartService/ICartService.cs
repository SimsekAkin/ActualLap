using MyWebStore.Models;

namespace MyWebStore.Services.CartService;
public interface ICartService
{
    Task AddToCartAsync(int productId);
    void RemoveFromCart(int productId);
    List<CartItem> GetCartItems();
    bool IncreaseQuantity(int productId);
    bool DecreaseQuantity(int productId);
    void ClearCart();
}