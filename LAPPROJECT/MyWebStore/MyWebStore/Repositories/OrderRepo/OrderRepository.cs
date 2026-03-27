using MyWebStore.Models;
using Microsoft.EntityFrameworkCore;

namespace MyWebStore.Repositories.OrderRepo;
public class OrderRepository: IOrderRepository
{
    private readonly AppDbContext _context;
    private readonly ILogger<OrderRepository> _logger;

    public OrderRepository(AppDbContext context, ILogger<OrderRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    //Retrieves all orders, with their related order details , products and related users from the database asynchronously.
    public async Task<IEnumerable<Order>> GetAllOrdersAsync()
    {
        try
        {
            return await _context.Orders
              .Include(o => o.OrderDetails) // Include related OrderDetails
              .ThenInclude(od => od.Product) // Include related Product for each OrderDetail
              .Include(o => o.User) // Include related User for each Order
              .AsNoTracking()
              .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while retrieving orders.");
            throw;
        }
    }

    // Retrieves an order by its ID, with its related order details , products and related user from the database asynchronously.
    public async Task<Order?> GetOrderByIdAsync(int id)
    {
        try
        {
            return await _context.Orders
              .Include(o => o.OrderDetails) // Include related OrderDetails
              .ThenInclude(od => od.Product) // Include related Product for each OrderDetail
              .Include(o => o.User) // Include related User for each Order
              .AsNoTracking()
              .FirstOrDefaultAsync(o => o.Id == id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while retrieving order with ID {OrderId}.", id);
            throw;
        }
    }

    // Adds a new order to the database asynchronously. It ensures that the order contains at least one order detail and that the order details 
    // are properly associated with the new order before saving it to the database.
    public async Task AddOrderAsync(Order order)
    {
        try
        {
            if (order.OrderDetails == null || !order.OrderDetails.Any())
            {
                throw new ArgumentException("Order must contain at least one order detail.", nameof(order));
            }

            // Ensure EF tracks details as children of the new order.
            foreach (var detail in order.OrderDetails)
            {
                detail.Order = order;
            }

            await _context.Orders.AddAsync(order);
            await _context.SaveChangesAsync();
        }
        catch(Exception ex)
        {
            _logger.LogError(ex, "An error occurred while adding a new order.");
            throw;
        }
    }

    // Updates an existing order in the database asynchronously.
    public async Task UpdateOrderAsync(Order order)
    {
        try
        {
            _context.Orders.Update(order);
            await _context.SaveChangesAsync();
        }
        catch(Exception ex)
        {
            _logger.LogError(ex, "An error occurred while updating order with ID {OrderId}.", order.Id);
            throw;
        }
    }

    // Deletes an order from the database asynchronously.
    public async Task DeleteOrderByIdAsync(int id)
    {
        try
        {
            await _context.Orders.Where(o => o.Id == id).ExecuteDeleteAsync();
            //SaveChangesAsync() is not needed because ExecuteDeleteAsync() directly deletes the record from the database 
        }
        catch(Exception ex)
        {
            _logger.LogError(ex, "An error occurred while deleting order with ID {OrderId}.", id);
            throw;
        }
    }
}
