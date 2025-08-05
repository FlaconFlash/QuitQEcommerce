namespace QuitQEcommerce.Models.DTOs.Order
{
    public class OrderItemDTO
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public double Price { get; set; }
        public double Subtotal { get; set; }
        public int SellerId { get; set; }
    }
}
