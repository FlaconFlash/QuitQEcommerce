using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuitQEcommerce.Models
{
    public class Address
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int AddressId { get; set; }

        [StringLength(50)]
        public string DoorNumber { get; set; } = string.Empty;

        [StringLength(100)]
        public string StreetName { get; set; } = string.Empty;

        [StringLength(100)]
        public string BuildingName { get; set; } = string.Empty;

        [ForeignKey("CityMaster")]
        public int CityId { get; set; }
        public CityMaster? CityMaster { get; set; }

        [StringLength(10)]
        public string Zipcode { get; set; } = string.Empty;

        [ForeignKey("StatusMaster")]
        public int Status { get; set; }
        public StatusMaster? StatusMaster { get; set; }

        public ICollection<User>? Users { get; set; }
        public ICollection<Seller>? Sellers { get; set; }
        public ICollection<Order>? Orders { get; set; }
    }
}
