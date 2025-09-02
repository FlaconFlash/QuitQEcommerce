using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic; 

namespace QuitQEcommerce.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public string? Gender { get; set; }
        public int? AddressId { get; set; }

        public int UserStatus { get; set; }

        [ForeignKey("AddressId")]
        public virtual Address? Address { get; set; }

        [ForeignKey("UserStatus")]
        public virtual PeopleStatusMaster? PeopleStatusMaster { get; set; }

        public virtual ICollection<UserRole>? UserRoles { get; set; }
        public virtual ICollection<Cart>? Carts { get; set; } 
        public virtual ICollection<Order>? Orders { get; set; } 
    }
}