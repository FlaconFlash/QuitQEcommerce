namespace QuitQEcommerce.Models.DTOs.Cart
{
    public class CartItemDTO
    {
        public int CartId { get; set; } // The ID of the specific cart entry
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string ProductThumbnail { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public double Price { get; set; } // Price of product when added to cart details
        public double Subtotal { get; set; }
    }
}
