using System.ComponentModel.DataAnnotations;

namespace MyWebStore.Models.Entities;

/// <summary>
/// The User class represents a user in the web store. 
/// It contains properties for the user's username, password hash, admin status, email, and address information. It also has a navigation property for the orders associated with the user.
/// </summary>
public class User
{
    public int Id { get; set; }
    [Required]
    public string Username { get; set; }= string.Empty;
    [Required]
    public string PasswordHash { get; set; }= string.Empty;
    [Required]
    public bool IsAdmin { get; set; }// if there is no login , we can remove this property.
    [Required]
    [EmailAddress]
    public string Email { get; set; }= string.Empty;
    public string? Address { get; set; }
    public string? PhoneNumber { get; set; }

    // Navigation property for orders
    //if a user can create account without placing an order, then we need to make this collection nullable
    //if a user must place an order to create an account, then we can make this collection non-nullable, initialize it to an empty list, and remove the nullability
    public ICollection<Order>? Orders { get; set; }
}