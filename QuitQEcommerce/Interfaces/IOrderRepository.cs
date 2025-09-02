using QuitQEcommerce.Models;
using QuitQEcommerce.Models.DTOs.Order;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace QuitQEcommerce.Interfaces
{
    public interface IOrderRepository : IRepositoryDB<Order, int>
    {
        Task<ICollection<Order>> GetOrdersByUserId(int userId);
        Task<Order?> GetOrderWithDetails(int orderId);
        Task<ICollection<Order>> GetOrdersBySellerId(int sellerId);
    }
}