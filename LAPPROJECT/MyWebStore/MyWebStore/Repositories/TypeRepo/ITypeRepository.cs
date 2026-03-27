using MyWebStore.Models;

namespace MyWebStore.Repositories.TypeRepo;

public interface  ITypeRepository
{
    Task AddTypeAsync(MyWebStore.Models.Entities.Type type);
    Task<IEnumerable<MyWebStore.Models.Entities.Type>> GetAllTypesAsync();   
    Task DeleteTypeByIdAsync(int id);
}