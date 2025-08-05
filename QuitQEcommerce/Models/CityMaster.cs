using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Net;

namespace QuitQEcommerce.Models
{
    public class CityMaster
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CityId { get; set; }

        [Required]
        [StringLength(50)]
        public string CityName { get; set; } = string.Empty;

        [ForeignKey("StateMaster")]
        public int StateId { get; set; }
        public StateMaster? StateMaster { get; set; }

        [ForeignKey("StatusMaster")]
        public int Status { get; set; }
        public StatusMaster? StatusMaster { get; set; }

        public ICollection<Address>? Addresses { get; set; }
    }
}
