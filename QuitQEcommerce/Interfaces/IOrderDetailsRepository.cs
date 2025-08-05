using QuitQEcommerce.Models;

namespace QuitQEcommerce.Interfaces
{
    public interface IOrderDetailsRepository : IRepositoryDB<OrderDetails, int>
    {
        Task<ICollection<OrderDetails>> GetOrderDetailsByOrderId(int orderId);
    }
}
