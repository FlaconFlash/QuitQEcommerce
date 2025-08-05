using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuitQEcommerce.Models
{
    public class StateMaster
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int StateId { get; set; }

        [Required]
        [StringLength(50)]
        public string StateName { get; set; } = string.Empty;

        [ForeignKey("CountryMaster")]
        public int CountryId { get; set; }
        public CountryMaster? CountryMaster { get; set; }

        [ForeignKey("StatusMaster")]
        public int Status { get; set; }
        public StatusMaster? StatusMaster { get; set; }

        public ICollection<CityMaster>? Cities { get; set; }
    }
}
