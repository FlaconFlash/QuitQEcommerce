using System.ComponentModel.DataAnnotations;

namespace QuitQEcommerce.Models.DTOs.Cart
{
    public class AddToCartDTO
    {
        [Required]
        public int UserId { get; set; }
        [Required]
        public int ProductId { get; set; }
        [Required]
        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }
        // Price should be fetched from Product and set in CartService to avoid manipulation
    }
}
