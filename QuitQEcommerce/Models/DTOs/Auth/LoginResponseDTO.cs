// QuitQEcommerce.Models.DTOs.Auth/LoginResponseDTO.cs
namespace QuitQEcommerce.Models.DTOs.Auth
{
    public class LoginResponseDTO
    {
        public string Username { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public int? RefId { get; set; } // Add this property
    }
}