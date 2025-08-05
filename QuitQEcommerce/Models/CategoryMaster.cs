using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuitQEcommerce.Models
{
    public class CategoryMaster
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CategoryId { get; set; }

        [Required]
        [StringLength(100)]
        public string CategoryName { get; set; } = string.Empty;

        [ForeignKey("StatusMaster")]
        public int Status { get; set; }
        public StatusMaster? StatusMaster { get; set; }

        public ICollection<Product>? Products { get; set; }
    }
}
