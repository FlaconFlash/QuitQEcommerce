using System.ComponentModel.DataAnnotations;

namespace QuitQEcommerce.Models.DTOs.Cart
{
    public class UpdateCartItemDTO
    {
        [Required]
        public int CartId { get; set; } // The ID of the specific cart entry
        [Required]
        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }
    }
}
