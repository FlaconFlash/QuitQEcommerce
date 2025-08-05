//QuitQEcommerce.Models.DTOs.Authentication/RegisterUserRequestDTO.cs
using System.ComponentModel.DataAnnotations;

namespace QuitQEcommerce.Models.DTOs.Authentication
{
    public class RegisterUserRequestDTO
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

        // Make AddressId nullable
        public int? AddressId { get; set; } // CHANGED from int to int?

        public string? PhoneNumber { get; set; }
        public string? Gender { get; set; }
    }
}