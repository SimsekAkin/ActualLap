using MyWebStore.Repositories.ProductRepo;
using MyWebStore.Models.Enums;
using MyWebStore.Models;

namespace MyWebStore.Services.ProductService;

/// <summary>
/// The ProductService class provides methods for managing products in the application. It interacts with the IProductRepository to perform 
/// CRUD operations on products and uses the AppDbContext to save changes to the database. The UpdateProductAsync method checks if the product exists,
///  compares the existing product with the updated product, and updates the product if there are changes. 
/// It returns an UpdateEnum value indicating the result of the update operation (NotFound, NoChanges, or Updated).
/// </summary>
public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;
    private readonly AppDbContext _context;

    public ProductService(IProductRepository productRepository, AppDbContext context)
    {
        _productRepository = productRepository;
        _context = context;
    }

    // The UpdateProductAsync method checks if the product exists, compares the existing product with the updated product, and updates the product 
    // if there are changes.
    public async Task<UpdateEnum> UpdateProductAsync(Product product)
    {
        var existingProduct = await _productRepository.GetProductByIdAsync(product.Id);
        if (existingProduct == null)
        {
            return UpdateEnum.NotFound;
        }

        if (existingProduct.Name == product.Name &&
            existingProduct.Description == product.Description &&
            existingProduct.Price == product.Price &&
            existingProduct.ImageUrl == product.ImageUrl &&
            existingProduct.TypeId == product.TypeId)
        {
            return UpdateEnum.NoChanges;
        }

        existingProduct.Name = product.Name;
        existingProduct.Description = product.Description;
        existingProduct.Price = product.Price;
        existingProduct.ImageUrl = product.ImageUrl;
        existingProduct.TypeId = product.TypeId;

        _context.Products.Update(existingProduct);
        await _context.SaveChangesAsync();

        return UpdateEnum.Updated;
    }

}