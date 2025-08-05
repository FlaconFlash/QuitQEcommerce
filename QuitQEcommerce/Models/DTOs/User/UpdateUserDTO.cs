using System.ComponentModel.DataAnnotations;

namespace QuitQEcommerce.Models.DTOs.User
{
    public class UpdateUserDTO
    {
        [Required]
        public int UserId { get; set; }
        public string? UserName { get; set; }
        [EmailAddress]
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Gender { get; set; }
        public int? AddressId { get; set; }
        public int? UserStatus { get; set; } // PeopleStatusMaster ID
    }
}
