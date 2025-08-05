using System.ComponentModel.DataAnnotations;

namespace QuitQEcommerce.Models.DTOs.Product
{
    public class AddProductDTO
    {
        [Required]
        public string ProductName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        [Required]
        [Range(0.0, double.MaxValue)]
        public double Price { get; set; }
        [Required]
        [Range(0, int.MaxValue)]
        public int Stock { get; set; }
        public string ThumbnailImage { get; set; } = string.Empty; // URL or base64
        [Required]
        public int SellerId { get; set; }
        [Required]
        public int CategoryId { get; set; }
        public int ProductStatus { get; set; } = 1; // Default to 'Available'
    }
}
