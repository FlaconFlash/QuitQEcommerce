using System.ComponentModel.DataAnnotations;

namespace QuitQEcommerce.Models.DTOs.Seller
{
    public class UpdateSellerDTO
    {
        [Required]
        public int SellerId { get; set; }
        public string? SellerName { get; set; }
        [EmailAddress]
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public int? AddressId { get; set; }
        public int? SellerStatus { get; set; } // PeopleStatusMaster ID
    }
}
