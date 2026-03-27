using MyWebStore.Models;
using Microsoft.EntityFrameworkCore;

namespace MyWebStore.Repositories.TypeRepo;

/// <summary>
/// The TypeRepository class is responsible for handling data operations related to types in the web store. 
/// It implements the ITypeRepository interface and uses the AppDbContext to interact with the database
/// </summary>
public class TypeRepository:ITypeRepository
{
    private readonly AppDbContext _context;
    private readonly ILogger<TypeRepository> _logger;

      public TypeRepository(AppDbContext context, ILogger<TypeRepository> logger)
      {
        _context = context;
        _logger = logger;
      }

    //Adds a new type to the database asynchronously.
    public async Task AddTypeAsync(MyWebStore.Models.Entities.Type type)
    {
        try
        {
            await _context.Types.AddAsync(type);
            await _context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while adding a new type.");
            throw;
        }
    }

    //Retrieves all types from the database asynchronously.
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

    //Deletes a type by its ID from the database asynchronously.
    public async Task DeleteTypeByIdAsync(int id)
    {
        try
        {
            MyWebStore.Models.Entities.Type? type= await _context.Types.FindAsync(id);
            if (type != null)            {
                _context.Types.Remove(type); //or we can write _context.Types.Where(t=>t.Id==id).ExecuteDeleteAsync() without SaveChangesAsync() because ExecuteDeleteAsync() will directly execute the delete command in the database without tracking the entities in the context.
                await _context.SaveChangesAsync();
            }
        }
        catch(Exception ex)
        {
            _logger.LogError(ex, "An error occured while deleting type with ID {TypeId}.",id);
            throw;
        }
    }
}