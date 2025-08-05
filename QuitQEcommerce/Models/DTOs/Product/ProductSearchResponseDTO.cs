namespace QuitQEcommerce.Models.DTOs.Product
{
    public class ProductSearchResponseDTO
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public double Price { get; set; }
        public string ThumbnailImage { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public string SellerName { get; set; } = string.Empty;
        public int Stock { get; set; }
    }
}
