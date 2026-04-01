using MyWebStore.Models;
using Microsoft.EntityFrameworkCore;

namespace MyWebStore.Repositories.ProductRepo;

/// <summary>
/// The ProductRepository class is responsible for handling data operations related to products in the web store. 
/// It implements the IProductRepository interface and uses the AppDbContext to interact with the database.
/// </summary>
public class ProductRepository : IProductRepository
{
        private readonly AppDbContext _context; // DB context injected via DI.
        private readonly ILogger<ProductRepository> _logger; // Logs repository-level failures.

        public ProductRepository(AppDbContext context, ILogger<ProductRepository> logger)
        {
            _context = context;
            _logger = logger;
        }


        // Returns all products; when search text exists, filters by product name or category name.
        public async Task<IEnumerable<Product>> GetAllProductsAsync(string? searchQuery = null)
        {
            try
            {
                if(!string.IsNullOrWhiteSpace(searchQuery)) // if search funktion is not needed
                {
                    string query = searchQuery.Trim();//remove whitespace 
                    string pattern = $"%{query}%";// EF Core's pattern for SQL LIKE operator, allowing partial matches anywhere in the string.
                    return await _context.Products// retrieves product list from the database, 
                        .Include(p => p.Type)//including their related Type entities, 
                        .AsNoTracking()//ensures the entities are not tracked by the context, improving performance for read-only operations.
                        .Where(p =>
                            EF.Functions.Like(p.Name, pattern) ||
                            (p.Type != null && EF.Functions.Like(p.Type.Name, pattern)))// applies filtering based on the search query.
                        .ToListAsync();
                }
                else//otherwise returns all products without filtering.
                {
                    return await _context.Products
                    .Include(p => p.Type)//including their related Type entities,
                    .AsNoTracking()//ensures the entities are not tracked by the context, improving performance for read-only operations.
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
            .Include(p => p.Type)//including their related Type entities,
              .AsNoTracking()//ensures the entities are not tracked by the context, improving performance for read-only operations.
              .FirstOrDefaultAsync(p => p.Id == id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while retrieving product with ID {ProductId}.", id);
            throw;
        }
    }

    // Adds a new product to the database asynchronously.
    public async Task AddProductAsync(Product product)
    {
        try
        {
            await _context.Products.AddAsync(product);//Stores the new product entity in the context's change tracker, marking it for insertion.
            await _context.SaveChangesAsync();//Persists all changes made in the context to the database.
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