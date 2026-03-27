using MyWebStore.Models;
using Microsoft.EntityFrameworkCore;

namespace MyWebStore.Repositories.ProductRepo;

/// <summary>
/// The ProductRepository class is responsible for handling data operations related to products in the web store. 
/// It implements the IProductRepository interface and uses the AppDbContext to interact with the database.
/// </summary>
public class ProductRepository:IProductRepository
{
    private readonly AppDbContext _context;
    private readonly ILogger<ProductRepository> _logger;

      public ProductRepository(AppDbContext context, ILogger<ProductRepository> logger)
      {
        _context = context;
        _logger = logger;
      }


    // Retrieves all products from the database asynchronously.
    // The method supports an optional search query to filter products by name or type.
      public async Task<IEnumerable<Product>> GetAllProductsAsync(string? searchQuery = null)
      {
          try
          { 
            if(!string.IsNullOrWhiteSpace(searchQuery)) // if search funktion is not needed, this <if clause> can be removed.
            {
                string query = searchQuery.Trim();//remove whitespace 
                string pattern = $"%{query}%";
                return await _context.Products
                    .Include(p => p.Type)
                    .AsNoTracking()
                    .Where(p =>
                        EF.Functions.Like(p.Name, pattern) ||
                        (p.Type != null && EF.Functions.Like(p.Type.Name, pattern)))
                    .ToListAsync();
            }
            else
            {
                return await _context.Products
                    .Include(p => p.Type)
                    .AsNoTracking()
                    .ToListAsync();
            }
        
          }
          catch (Exception ex)
          {
            _logger.LogError(ex, "An error occurred while retrieving products.");
            throw;
          }
      }

    // Retrieves a product by its ID from the database asynchronously.
    public async Task<Product?> GetProductByIdAsync(int id)
    {
        try
        {
            return await _context.Products
                            .Include(p => p.Type)
              .AsNoTracking()
              .FirstOrDefaultAsync(p => p.Id == id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while retrieving product with ID {ProductId}.", id);
            throw;
        }
    }

    // Retrieves products by their type ID from the database asynchronously.
    public async Task<IEnumerable<Product>> GetProductsByTypeIdAsync(int typeId)
    {
        try
        {
            return await _context.Products
              .AsNoTracking()
              .Where(p => p.TypeId == typeId)
              .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while retrieving products with Type ID {TypeId}.", typeId);
            throw;
        }
    }

    // Adds a new product to the database asynchronously.
    public async Task AddProductAsync(Product product)
    {
        try
        {
            await _context.Products.AddAsync(product);
            await _context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while adding a new product.");
            throw;
        }
    }   

    // Deletes a product from the database asynchronously.
    public async Task DeleteProductByIdAsync(int id)
    {
        try
        {
            await _context.Products.Where(p => p.Id == id).ExecuteDeleteAsync();
            //SaveChangesAsync() is not needed because ExecuteDeleteAsync() directly deletes the record from the database 
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while deleting product with ID {ProductId}.", id);
            throw;
        }
    }
}