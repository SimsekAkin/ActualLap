using System.ComponentModel.DataAnnotations;

namespace MyWebStore.Models.Entities;

/// <summary>
/// The Type class represents a product type in the web store. 
/// It contains properties for the type ID and name. It also has a navigation property for the products associated with the type.
/// </summary>
public class Type   
{
    public int Id { get; set; }
    [Required]
    public string Name { get; set; } = string.Empty;

    // Navigation property for products
    public ICollection<Product> Products { get; set; } = new List<Product>();
}