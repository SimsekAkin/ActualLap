using MyWebStore.Models;
using MyWebStore.Models.Enums;

namespace MyWebStore.Services.ProductService;

public interface IProductService
{
    Task<UpdateEnum> UpdateProductAsync(Product product);
}