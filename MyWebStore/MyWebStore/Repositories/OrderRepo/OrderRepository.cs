using MyWebStore.Models;

namespace MyWebStore.Repositories.OrderRepo;

/// <summary>
/// EF Core implementation of <see cref="IOrderRepository"/>.
/// Persists finalized orders and their line items.
/// </summary>
public class OrderRepository : IOrderRepository
{
    private readonly AppDbContext _context; // DB context injected from DI.
    private readonly ILogger<OrderRepository> _logger; // Logs repository-level failures.

    public OrderRepository(AppDbContext context, ILogger<OrderRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    // Inserts a new order and its line items.
    // The Order object must have its OrderDetails collection populated with at least one item.
    // EF Core will handle the INSERTs for both the Order and its related OrderDetails in a single transaction.
    public async Task AddOrderAsync(Order order)
    {
        try
        {
            // If there are no order details, the order is invalid. We should not attempt to save it.
            if (order.OrderDetails == null || !order.OrderDetails.Any())
            {
                throw new ArgumentException("Order must contain at least one order detail.", nameof(order));
            }

            // Ensure EF tracks details as children of the new order.
            foreach (var detail in order.OrderDetails)// For each OrderDetail in the Order's collection, we set its Order navigation property to the parent Order. 
            {
                detail.Order = order;
            }

            await _context.Orders.AddAsync(order);//Saves the new Order entity to the database. EF Core will also save the related OrderDetails because they are tracked as part of the Order's object graph.
            await _context.SaveChangesAsync();//persists the changes to the database. 
        }
        catch(Exception ex)
        {
            _logger.LogError(ex, "An error occurred while adding a new order.");
            throw;
        }
    }
}
