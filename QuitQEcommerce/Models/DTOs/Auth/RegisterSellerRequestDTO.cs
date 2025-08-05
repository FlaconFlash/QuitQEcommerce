// QuitQEcommerce.Models.DTOs.Authentication/RegisterSellerRequestDTO.cs
using System.ComponentModel.DataAnnotations;

namespace QuitQEcommerce.Models.DTOs.Authentication
{
    public class RegisterSellerRequestDTO
    {
        [Required(ErrorMessage = "Username cannot be empty.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Username must be between 3 and 100 characters.")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email cannot be empty.")]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password cannot be empty.")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters long.")]
        public string Password { get; set; } = string.Empty;

        // Ensure AddressId is nullable
        public int? AddressId { get; set; }

        // RENAMED from ShopName to SellerName to match Seller model
        [Required(ErrorMessage = "Seller name cannot be empty.")]
        public string SellerName { get; set; } = string.Empty; // CHANGED THIS LINE

        [Required(ErrorMessage = "Shop description cannot be empty.")]
        public string ShopDescription { get; set; } = string.Empty;

        public string? PhoneNumber { get; set; }
    }
}