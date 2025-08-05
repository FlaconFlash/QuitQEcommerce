using System.ComponentModel.DataAnnotations;

namespace QuitQEcommerce.Models.DTOs.Order
{
    public class UpdateOrderStatusDTO
    {
        [Required]
        public int OrderId { get; set; }
        [Required]
        public int NewStatusId { get; set; } // OrderStatusMaster ID
    }
}
