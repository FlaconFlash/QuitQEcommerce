using QuitQEcommerce.Models.DTOs.Order;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace QuitQEcommerce.Interfaces
{
    public interface IOrderService
    {
        Task<OrderDTO> GetOrderDetails(int orderId);
        Task<ICollection<OrderDTO>> GetOrdersByUserId(int userId);
        Task<OrderDTO> UpdateOrderStatus(UpdateOrderStatusDTO updateStatusDTO);
        Task<OrderDTO> CancelOrder(int orderId, int userId, string userRole);

        // NEW: Method to get orders for a specific seller
        Task<ICollection<OrderDTO>> GetOrdersBySellerId(int sellerId);
    }
}