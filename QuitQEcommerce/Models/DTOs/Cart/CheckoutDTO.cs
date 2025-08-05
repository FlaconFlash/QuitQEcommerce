using System.ComponentModel.DataAnnotations;

namespace QuitQEcommerce.Models.DTOs.Cart
{
    public class CheckoutDTO
    {
        [Required]
        public int UserId { get; set; }
        [Required]
        public int ShippingAddressId { get; set; }
        // Potentially other payment related info
    }
}
