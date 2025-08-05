using System.ComponentModel.DataAnnotations;

namespace QuitQEcommerce.Models.DTOs.Product
{
    public class UpdateProductDTO
    {
        [Required]
        public int ProductId { get; set; }
        public string? ProductName { get; set; }
        public string? Description { get; set; }
        [Range(0.0, double.MaxValue)]
        public double? Price { get; set; }
        [Range(0, int.MaxValue)]
        public int? Stock { get; set; }
        public string? ThumbnailImage { get; set; }
        public int? CategoryId { get; set; }
        public int? ProductStatus { get; set; }
    }
}
