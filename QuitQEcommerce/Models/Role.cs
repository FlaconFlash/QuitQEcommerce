namespace QuitQEcommerce.Models
{
    public class Role
    {
        public int RoleId { get; set; } // Primary Key for the Role
        public string RoleName { get; set; } = string.Empty; // e.g., "Admin", "Seller", "Buyer"

        // Navigation property for the many-to-many relationship with User
        public ICollection<UserRole>? UserRoles { get; set; }
    }
}
