using MyWebStore.Models;

namespace MyWebStore.Repositories.OrderRepo;

/// <summary>
/// Defines the write contract for persisting completed orders.
/// </summary>
public interface IOrderRepository
{
    /// <summary>
    /// Inserts a new order with its order-details into the database.
    /// </summary>
    Task AddOrderAsync(Order order);
}