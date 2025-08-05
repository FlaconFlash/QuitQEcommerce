namespace QuitQEcommerce.Models.DTOs.Auth
{
    public class RegisterSellerResponseDTO
    {
        public int SellerId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Message { get; set; } = "Seller registration successful.";
    }
}
