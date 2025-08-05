using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuitQEcommerce.Models
{
    public class Product
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ProductId { get; set; }

        [Required]
        [StringLength(100)]
        public string ProductName { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        [Range(0.0, double.MaxValue)]
        public double Price { get; set; }

        [Range(0, int.MaxValue)]
        public int Stock { get; set; }

        public string ThumbnailImage { get; set; } = string.Empty;

        [ForeignKey("Seller")]
        public int SellerId { get; set; }
        public Seller? Seller { get; set; }

        [ForeignKey("CategoryMaster")]
        public int CategoryId { get; set; }
        public CategoryMaster? CategoryMaster { get; set; }

        [ForeignKey("ProductStatusMaster")]
        public int ProductStatus { get; set; }
        public ProductStatusMaster? ProductStatusMaster { get; set; }

        public ICollection<ProductImages>? ProductImages { get; set; }
        public ICollection<Cart>? Carts { get; set; }
        public ICollection<OrderDetails>? OrderDetails { get; set; }
        public ICollection<CartDetails>? CartDetails { get; set; } // Linked to CartDetails
    }
}
