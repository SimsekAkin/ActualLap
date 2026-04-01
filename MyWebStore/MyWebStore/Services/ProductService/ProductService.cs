using MyWebStore.Repositories.ProductRepo;
using MyWebStore.Models.Enums;
using MyWebStore.Models;

namespace MyWebStore.Services.ProductService;

/// <summary>
/// Business-logic layer for product update operations.
/// Keeps controller actions thin by centralizing "not found / no changes / updated" decisions.
/// </summary>
public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository; // Read lookup for existing products.
    private readonly AppDbContext _context; // Write persistence context for the final update.

    public ProductService(IProductRepository productRepository, AppDbContext context)
    {
        _productRepository = productRepository;
        _context = context;
    }

    // Returns NotFound when product does not exist, NoChanges when payload equals DB, otherwise writes update and returns Updated.
    public async Task<UpdateEnum> UpdateProductAsync(Product product)
    {
        var existingProduct = await _productRepository.GetProductByIdAsync(product.Id); // retrieve the existing product from the database using the repository.
        //  This allows us to check if the product exists and compare it with the incoming product data.

        if (existingProduct == null)// If the product does not exist, return NotFound.
        {
            return UpdateEnum.NotFound;
        }

        if (existingProduct.Name == product.Name &&
            existingProduct.Description == product.Description &&
            existingProduct.Price == product.Price &&
            existingProduct.ImageUrl == product.ImageUrl &&
            existingProduct.TypeId == product.TypeId)// If the incoming product data is the same as the existing data, return NoChanges.
        {
            return UpdateEnum.NoChanges;
        }

        // Copy incoming values onto the existing entity before persisting.
        existingProduct.Name = product.Name;
        existingProduct.Description = product.Description;
        existingProduct.Price = product.Price;
        existingProduct.ImageUrl = product.ImageUrl;
        existingProduct.TypeId = product.TypeId;

        _context.Products.Update(existingProduct); // update the existing product entity in the context. 
        await _context.SaveChangesAsync(); // Executes UPDATE statement.

        return UpdateEnum.Updated;
    }

}