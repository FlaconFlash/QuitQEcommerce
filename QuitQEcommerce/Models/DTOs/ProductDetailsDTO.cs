namespace QuitQEcommerce.Models.DTOs
{
    public class ProductDetailsDTO
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public double Price { get; set; }
        public int Stock { get; set; }
        public string ThumbnailImage { get; set; } = string.Empty;
        public string SellerName { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public string ProductStatusName { get; set; } = string.Empty; // From ProductStatusMaster
        public List<string> ImageUrls { get; set; } = new List<string>();
    }
}
