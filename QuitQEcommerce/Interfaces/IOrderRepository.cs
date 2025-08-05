using QuitQEcommerce.Models;

namespace QuitQEcommerce.Interfaces
{
    public interface IOrderRepository : IRepositoryDB<Order, int>
    {
        Task<ICollection<Order>> GetOrdersByUserId(int userId);
        Task<Order?> GetOrderWithDetails(int orderId);
    }
}
