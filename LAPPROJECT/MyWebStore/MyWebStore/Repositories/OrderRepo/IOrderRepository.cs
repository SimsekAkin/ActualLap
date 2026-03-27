using MyWebStore.Models;

namespace MyWebStore.Repositories.OrderRepo;

public interface IOrderRepository
{
    Task<IEnumerable<Order>> GetAllOrdersAsync();
    Task<Order?> GetOrderByIdAsync(int id); 
    Task AddOrderAsync(Order order);
    Task UpdateOrderAsync(Order order);
    Task DeleteOrderByIdAsync(int id);
}