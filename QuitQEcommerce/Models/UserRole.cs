// QuitQEcommerce.Models/UserRole.cs
namespace QuitQEcommerce.Models
{
    public class UserRole
    {
        // Composite Primary Key properties (also Foreign Keys)
        public int UserId { get; set; } // Changed to int UserId to match User's PK
        public int RoleId { get; set; }     // Foreign Key to Role

        // Navigation properties
        public User User { get; set; } = null!; // Navigation property to the User
        public Role Role { get; set; } = null!; // Navigation property to the Role
    }
}
