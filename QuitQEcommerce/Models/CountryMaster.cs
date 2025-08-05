using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuitQEcommerce.Models
{
    public class CountryMaster
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CountryId { get; set; }

        [Required]
        [StringLength(50)]
        public string CountryName { get; set; } = string.Empty;

        [ForeignKey("StatusMaster")]
        public int Status { get; set; }
        public StatusMaster? StatusMaster { get; set; }

        public ICollection<StateMaster>? States { get; set; }
    }
}
