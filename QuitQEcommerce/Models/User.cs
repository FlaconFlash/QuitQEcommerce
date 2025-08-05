// QuitQEcommerce.Models/User.cs
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic; // Ensure this is included for ICollection

namespace QuitQEcommerce.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        // Make these properties nullable for flexibility, especially for Admin accounts
        public string? PhoneNumber { get; set; }
        public string? Gender { get; set; }
        public int? AddressId { get; set; } // Foreign key to Address table, now nullable

        public int UserStatus { get; set; }

        // Navigation properties
        [ForeignKey("AddressId")]
        public virtual Address? Address { get; set; }

        [ForeignKey("UserStatus")]
        public virtual PeopleStatusMaster? PeopleStatusMaster { get; set; }

        public virtual ICollection<UserRole>? UserRoles { get; set; }
        public virtual ICollection<Cart>? Carts { get; set; } // Assuming these exist
        public virtual ICollection<Order>? Orders { get; set; } // Assuming these exist
    }
}