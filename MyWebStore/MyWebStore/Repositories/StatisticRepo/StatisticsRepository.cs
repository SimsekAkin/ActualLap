using Microsoft.EntityFrameworkCore;
using MyWebStore.Models;

namespace MyWebStore.Repositories.StatisticRepo;
/// <summary>
/// EF Core implementation of <see cref="IStatisticsRepository"/>.
/// Provides read-only aggregate datasets for the statistics page.
/// </summary>
public class StatisticsRepository : IStatisticsRepository
{
	private readonly AppDbContext _context; // DB context used for aggregate queries.
	private readonly ILogger<StatisticsRepository> _logger; // Logs repository query failures.
	private const int RecentOrdersDaysRange = 28; // Last 4 weeks.

	public StatisticsRepository(AppDbContext context, ILogger<StatisticsRepository> logger)
	{
		_context = context;
		_logger = logger;
	}

	// Returns top 5 products by sold quantity.
	public async Task<List<ProductSales>> GetTopSellingProductsAsync()
	{
		try
		{
			return await _context.OrderDetails//retrieve orderdetails which contains the quantity of each product sold in each order
				.AsNoTracking()
				.Include(detail => detail.Product)//include the related product entity to access its name
				.GroupBy(detail => detail.Product.Name)//group by product name to aggregate sales metrics for each product
				.Select(group => new ProductSales//this will show the product name, total quantity sold, and number of distinct orders containing the product
				{
					ProductName = group.Key,//the product name is the key of the group
					TotalSoldQuantity = group.Sum(item => item.Quantity),//sum the quantity 
					OrderCount = group.Select(item => item.OrderId).Distinct().Count()//count the number of distinct orders that contain this product
				})
				.OrderByDescending(item => item.TotalSoldQuantity)//order by total sold quantity in descending order to get the top sellers first
				.ThenBy(item => item.ProductName)//if two products have the same total sold quantity, order by product name
				.Take(5)//take the top 5 products
				.ToListAsync();
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "An error occurred while retrieving top selling products.");
			throw;
		}
	}

	// Returns bottom 5 products by sold quantity.
	public async Task<List<ProductSales>> GetLeastSellingProductsAsync()
	{
		try
		{
			return await _context.OrderDetails//retrieve orderdetails which contains the quantity of each product sold in each order
				.AsNoTracking()
				.Include(detail => detail.Product)//include the related product entity to access its name
				.GroupBy(detail => detail.Product.Name)//group by product name to aggregate sales metrics for each product
				.Select(group => new ProductSales
				{
					ProductName = group.Key,//the product name is the key of the group
					TotalSoldQuantity = group.Sum(item => item.Quantity),//sum the quantity as grouped by product name
					OrderCount = group.Select(item => item.OrderId).Distinct().Count()//count the number of distinct orders that contain this product
				})
				.OrderBy(item => item.TotalSoldQuantity)//order by total sold quantity in ascending order to get the least sellers first
				.ThenBy(item => item.ProductName)//if two products have the same total sold quantity, order by product name
				.Take(5)//take the bottom 5 products
				.ToListAsync();
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "An error occurred while retrieving least selling products.");
			throw;
		}
	}

	// Returns orders created within the last 28 days.
	public async Task<List<RecentOrder>> GetLastFourWeeksOrdersAsync()
	{
		try
		{
			DateTime fourWeeksAgo = DateTime.UtcNow.AddDays(-RecentOrdersDaysRange);//calculate the last 4 weeks date by subtracting 28 days from the current date

			return await _context.Orders//retrieve orders from the database
				.AsNoTracking()
				.Where(order => order.OrderDate >= fourWeeksAgo)//filter orders to only include those created in the last 4 weeks
				.OrderByDescending(order => order.OrderDate)//order by order date in descending order to get the most recent orders first
				.Select(order => new RecentOrder//map each order to a RecentOrder view model
				{
					OrderId = order.Id,
					OrderDate = order.OrderDate,
					UserId = order.UserId,
					Total = order.Total
				})
				.ToListAsync();
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "An error occurred while retrieving last four weeks orders.");
			throw;
		}
	}
}