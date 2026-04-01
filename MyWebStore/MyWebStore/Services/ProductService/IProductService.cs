using MyWebStore.Models;
using MyWebStore.Models.Enums;

namespace MyWebStore.Services.ProductService;

/// <summary>
/// Defines business logic operations for product management.
/// </summary>
public interface IProductService
{
    /// <summary>
    /// Validates and updates an existing product.
    /// Returns <see cref="UpdateEnum.NotFound"/>, <see cref="UpdateEnum.NoChanges"/>, or <see cref="UpdateEnum.Updated"/>.
    /// </summary>
    Task<UpdateEnum> UpdateProductAsync(Product product);
}