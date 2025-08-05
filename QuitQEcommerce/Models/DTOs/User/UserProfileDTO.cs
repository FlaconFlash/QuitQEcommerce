namespace QuitQEcommerce.Models.DTOs.User
{
    public class UserProfileDTO
    {
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Gender { get; set; } = string.Empty;
        public int AddressId { get; set; }
        public string StatusName { get; set; } = string.Empty; // From PeopleStatusMaster
    }
}
