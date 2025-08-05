namespace QuitQEcommerce.Models.DTOs.Order
{
    public class OrderDTO
    {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public int ShippingAddressId { get; set; }
        public string ShippingAddressDetails { get; set; } = string.Empty; // Formatted address
        public string OrderStatusName { get; set; } = string.Empty;
        public List<OrderItemDTO> Items { get; set; } = new List<OrderItemDTO>();
        public double TotalAmount { get; set; }
    }
}
