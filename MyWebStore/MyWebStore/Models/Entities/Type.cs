using System.ComponentModel.DataAnnotations;

namespace MyWebStore.Models.Entities;

/// <summary>
/// Represents a product category/type (for example Rose, Tulip, Orchid).
/// </summary>
public class Type   
{
    public int Id { get; set; } // Primary key.
    [Required]
    public string Name { get; set; } = string.Empty; // Category name.

    public ICollection<Product> Products { get; set; } = new List<Product>(); // Products mapped to this category.
}