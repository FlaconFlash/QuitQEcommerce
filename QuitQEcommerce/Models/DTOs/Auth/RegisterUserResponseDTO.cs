namespace QuitQEcommerce.Models.DTOs.Auth
{
    public class RegisterUserResponseDTO
    {
        public int UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Message { get; set; } = "Registration successful.";
    }
}
