namespace QuitQEcommerce.Models.DTOs.Address
{
    public class AddressDTO
    {
        public int AddressId { get; set; }
        public string DoorNumber { get; set; } = string.Empty;
        public string StreetName { get; set; } = string.Empty;
        public string BuildingName { get; set; } = string.Empty;
        public string CityName { get; set; } = string.Empty;
        public string StateName { get; set; } = string.Empty;
        public string CountryName { get; set; } = string.Empty;
        public string Zipcode { get; set; } = string.Empty;
        public string StatusName { get; set; } = string.Empty;
    }
}
