namespace MyWebStore.Repositories.StatisticRepo;

using MyWebStore.Models;

/// <summary>
/// Read-only repository contract for statistics dashboards.
/// </summary>
public interface IStatisticsRepository
{
	/// <summary>Returns the 5 products with highest sold quantity.</summary>
	Task<List<ProductSales>> GetTopSellingProductsAsync();

	/// <summary>Returns the 5 products with lowest sold quantity.</summary>
	Task<List<ProductSales>> GetLeastSellingProductsAsync();

	/// <summary>Returns orders created in the most recent 28 days.</summary>
	Task<List<RecentOrder>> GetLastFourWeeksOrdersAsync();
}