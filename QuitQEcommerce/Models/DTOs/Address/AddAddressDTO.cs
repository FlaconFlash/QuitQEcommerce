using System.ComponentModel.DataAnnotations;

namespace QuitQEcommerce.Models.DTOs.Address
{
    public class AddAddressDTO
    {
        public string DoorNumber { get; set; } = string.Empty;
        [Required]
        public string StreetName { get; set; } = string.Empty;
        public string BuildingName { get; set; } = string.Empty;
        [Required]
        public int CityId { get; set; }
        [Required]
        [StringLength(10)]
        public string Zipcode { get; set; } = string.Empty;
        public int Status { get; set; } = 1; // Default to 'Active'
    }
}
