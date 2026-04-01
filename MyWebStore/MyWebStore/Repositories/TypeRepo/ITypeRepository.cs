namespace MyWebStore.Repositories.TypeRepo;

/// <summary>
/// Read contract for product categories (Type entities).
/// Used by admin product screens to build category dropdown options.
/// </summary>
public interface ITypeRepository
{
    /// <summary>Returns all category rows from the database.</summary>
    Task<IEnumerable<MyWebStore.Models.Entities.Type>> GetAllTypesAsync();
}