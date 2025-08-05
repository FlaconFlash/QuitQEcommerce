// QuitQEcommerce.Models.DTOs.Authentication/RegisterAdminDTO.cs
using System.ComponentModel.DataAnnotations;

namespace QuitQEcommerce.Models.DTOs.Authentication
{
    public class RegisterAdminDTO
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

        // PhoneNumber, Gender, AddressId are intentionally REMOVED from this DTO
    }
}