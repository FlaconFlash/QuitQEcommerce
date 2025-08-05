namespace QuitQEcommerce.Models.DTOs.Cart
{
    public class CartDTO
    {
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public List<CartItemDTO> Items { get; set; } = new List<CartItemDTO>();
        public double TotalAmount { get; set; }
    }
}
