using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuitQEcommerce.Models
{
    public class Order
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int OrderId { get; set; }

        public DateTime OrderDate { get; set; } = DateTime.Now;

        [ForeignKey("User")]
        public int UserId { get; set; }
        public User? User { get; set; }

        [ForeignKey("Address")]
        public int ShippingAddressId { get; set; }
        public Address? ShippingAddress { get; set; }

        [ForeignKey("OrderStatusMaster")]
        public int OrderStatus { get; set; }
        public OrderStatusMaster? OrderStatusMaster { get; set; }

        public ICollection<OrderDetails>? OrderDetails { get; set; }
    }
}
