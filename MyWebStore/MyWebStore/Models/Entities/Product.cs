using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace MyWebStore.Models.Entities;
/// <summary>
/// Represents a sellable product in the webshop catalog.
/// </summary>
public class Product
{
    public int Id { get; set; } // Primary key.
    [Required]
    public string Name { get; set; }= string.Empty; // Product name shown in catalog and invoice.
    [Required]
    public decimal Price { get; set; } // Unit sale price.
    public string? Description { get; set; } // Optional short/long product description.
    public string? ImageUrl { get; set; } // Optional image path or URL.
    [Required]
    public int TypeId { get; set; } // FK to Type.

    [ValidateNever] // Avoid validating related rows during product form binding.
    public ICollection<OrderDetail> OrderDetails { get; set; }= new List<OrderDetail>(); // Reverse navigation to line items.
    [ValidateNever]
    public Type Type { get; set; } = null!; // Category/type navigation.
}