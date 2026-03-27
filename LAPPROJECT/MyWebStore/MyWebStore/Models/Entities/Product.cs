using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace MyWebStore.Models.Entities;
/// <summary>
/// The Product class represents a product in the web store. 
/// It contains properties for the product's name, price, description, image URL, and type. It also has navigation properties for the order details and the type of the product.
/// </summary>
public class Product
{
    public int Id { get; set; }
    [Required]
    public string Name { get; set; }= string.Empty;
    [Required]
    public decimal Price { get; set; }
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }
    [Required]
    public int TypeId { get; set; }

    // Navigation property for products 
    [ValidateNever]// this prevents the validation of the OrderDetails collection when validating the Product model. This is useful because we don't want to validate the related entities when validating the main entity.
    public ICollection<OrderDetail> OrderDetails { get; set; }= new List<OrderDetail>();//if there is only orders table , then make this collection <order> instead of <orderdetail>
    [ValidateNever]
    public Type Type { get; set; } = null!;
}