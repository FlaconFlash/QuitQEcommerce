using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuitQEcommerce.Models
{
    public class Seller
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int SellerId { get; set; }

        [Required]
        [StringLength(100)]
        public string SellerName { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Email { get; set; } = string.Empty;

        // Password handled by AuthUser for login
        [StringLength(15)]
        public string PhoneNumber { get; set; } = string.Empty;

        [ForeignKey("Address")]
        public int AddressId { get; set; }
        public Address? Address { get; set; }

        [ForeignKey("PeopleStatusMaster")]
        public int SellerStatus { get; set; }
        public PeopleStatusMaster? PeopleStatusMaster { get; set; }

        public ICollection<Product>? Products { get; set; }
    }
}
