using System.ComponentModel.DataAnnotations;

namespace MyWebStore.Models.Entities;

/// <summary>
/// Represents an application user who can register, log in, and place orders.
/// </summary>
public class User
{
    public int Id { get; set; } // Primary key.
    [Required]
    public string Username { get; set; }= string.Empty; // Display/user name.
    [Required]
    public string PasswordHash { get; set; }= string.Empty; // BCrypt hashed password.
    [Required]
    public bool IsAdmin { get; set; } // Controls admin-only UI and operations.
    [Required]
    [EmailAddress]
    public string Email { get; set; }= string.Empty; // Unique login identifier.
    [Required]
    [StringLength(200)]
    public string Address { get; set; } = string.Empty; // Billing address in current domain rules.
    public string? PhoneNumber { get; set; } // Optional phone contact.

    //Navigation properties
    public ICollection<Order>? Orders { get; set; } // Orders created by this user.
}