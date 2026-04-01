using MyWebStore.Models;

namespace MyWebStore.Repositories.ProductRepo;
/// <summary>
/// Defines data-access operations for products.
/// Used by storefront, admin screens, and cart logic.
/// </summary>
public interface IProductRepository
{
        /// <summary>Returns all products, optionally filtered by name/type search text.</summary>
        Task<IEnumerable<Product>> GetAllProductsAsync(string? searchQuery = null);

        /// <summary>Returns one product by primary key, or null when not found.</summary>
        Task<Product?> GetProductByIdAsync(int id);

        /// <summary>Inserts a new product row.</summary>
        Task AddProductAsync(Product product);

        /// <summary>Deletes the product row for the given ID.</summary>
        Task DeleteProductByIdAsync(int id);
}
