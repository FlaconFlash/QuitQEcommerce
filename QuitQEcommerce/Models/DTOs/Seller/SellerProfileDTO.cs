namespace QuitQEcommerce.Models.DTOs.Seller
{
    public class SellerProfileDTO
    {
        public int SellerId { get; set; }
        public string SellerName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public int AddressId { get; set; }
        public string StatusName { get; set; } = string.Empty; // From PeopleStatusMaster
    }
}
