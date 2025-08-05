using System.ComponentModel.DataAnnotations;

namespace QuitQEcommerce.Models.DTOs.Product
{
    public class AddProductImageDTO
    {
        [Required]
        public int ProductId { get; set; }
        [Required]
        public string ImageUrl { get; set; } = string.Empty;
        public int Status { get; set; } = 1; // Default to 'Active'
    }
}
