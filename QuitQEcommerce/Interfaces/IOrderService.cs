using QuitQEcommerce.Models.DTOs.Order;

namespace QuitQEcommerce.Interfaces
{
    public interface IOrderService
    {
        Task<OrderDTO> GetOrderDetails(int orderId);
        Task<ICollection<OrderDTO>> GetOrdersByUserId(int userId);
        Task<OrderDTO> UpdateOrderStatus(UpdateOrderStatusDTO updateStatusDTO);
        // Cancel order, return order, etc.
    }
}
