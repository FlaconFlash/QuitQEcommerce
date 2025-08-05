using System.ComponentModel.DataAnnotations;

namespace QuitQEcommerce.Models
{
    public class AuthUser
    {
        [Key] // Assuming Username is the primary key for AuthUser
        public string Username { get; set; } = string.Empty;

        [Required]
        public byte[] Password { get; set; } // Hashed password

        [Required]
        public byte[] HashKey { get; set; } // Salt

        [Required]
        [StringLength(20)] // e.g., "User", "Seller", "Admin"
        public string Role { get; set; } = string.Empty;

        // Optional: Reference to the actual User or Seller entity if needed for direct navigation.
        // If not directly linking, services will use RefId to find the main entity.
        public int? RefId { get; set; } // Can store UserId or SellerId
        // [ForeignKey("RefId")]
        // public User? User { get; set; } // Example: if AuthUser maps to a User
        // [ForeignKey("RefId")]
        // public Seller? Seller { get; set; } // Example: if AuthUser maps to a Seller
    }
}
