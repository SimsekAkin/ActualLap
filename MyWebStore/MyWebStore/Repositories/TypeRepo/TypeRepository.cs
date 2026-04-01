using MyWebStore.Models;
using Microsoft.EntityFrameworkCore;

namespace MyWebStore.Repositories.TypeRepo;

/// <summary>
/// EF Core implementation of <see cref="ITypeRepository"/>.
/// Provides read access to product categories used in admin product forms.
/// </summary>
public class TypeRepository : ITypeRepository
{
    private readonly AppDbContext _context; // DB context injected from DI.
    private readonly ILogger<TypeRepository> _logger; // Logs repository-level failures.

    public TypeRepository(AppDbContext context, ILogger<TypeRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    // Returns all categories. AsNoTracking keeps the query read-only and cheaper.
    public async Task<IEnumerable<MyWebStore.Models.Entities.Type>> GetAllTypesAsync()
    {
        try
        {
            return await _context.Types.AsNoTracking().ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while retrieving types.");
            throw;
        }
    }
}