// QuitQEcommerce/Interfaces/IOrderRepository.cs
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

        // NEW: Method to get all orders with details for a specific seller
        Task<ICollection<Order>> GetOrdersBySellerId(int sellerId);
    }
}