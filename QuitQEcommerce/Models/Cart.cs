using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuitQEcommerce.Models
{
    public class Cart
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CartId { get; set; }

        [ForeignKey("User")]
        public int UserId { get; set; }
        public User? User { get; set; }

        [ForeignKey("Product")]
        public int ProductId { get; set; }
        public Product? Product { get; set; }

        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }

        public DateTime AddedDate { get; set; } = DateTime.Now;

        // No direct price here as per your SQL schema, price will be in CartDetails.
        // The unique constraint (user_id, product_id) will be handled in the DbContext fluent API.

        public ICollection<CartDetails>? CartDetails { get; set; }
    }
}
