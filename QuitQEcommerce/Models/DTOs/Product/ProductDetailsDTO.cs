namespace QuitQEcommerce.Models.DTOs.Product
{
    public class ProductImageDTO
    {
        public int Sino { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
    }

    public class ProductDetailsDTO
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public double Price { get; set; }
        public int Stock { get; set; }
        public string ThumbnailImage { get; set; } = string.Empty;
        public int SellerId { get; set; }
        public string SellerName { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public string ProductStatusName { get; set; } = string.Empty;
        public List<ProductImageDTO> ProductImages { get; set; } = new List<ProductImageDTO>();
    }
}