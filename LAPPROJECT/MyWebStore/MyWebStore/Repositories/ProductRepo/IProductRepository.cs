using MyWebStore.Models;

namespace MyWebStore.Repositories.ProductRepo;
/// <summary>
/// The IProductRepository interface defines the contract for a product repository in the web store. 
/// It declares methods for retrieving, adding, updating, and deleting products from the database.
/// </summary>
public interface IProductRepository
{
        Task<IEnumerable<Product>> GetAllProductsAsync(string? searchQuery = null);
        Task<Product?> GetProductByIdAsync (int id);
        Task<IEnumerable<Product>> GetProductsByTypeIdAsync(int typeId);
        Task AddProductAsync(Product product);
        Task DeleteProductByIdAsync(int id);
}
