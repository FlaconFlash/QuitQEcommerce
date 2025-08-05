using AutoMapper;
using QuitQEcommerce.Exceptions;
using QuitQEcommerce.Interfaces;
using QuitQEcommerce.Models.DTOs.Order;

namespace QuitQEcommerce.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IMapper _mapper;

        public OrderService(IOrderRepository orderRepository, IMapper mapper)
        {
            _orderRepository = orderRepository;
            _mapper = mapper;
        }

        public async Task<OrderDTO> GetOrderDetails(int orderId)
        {
            var order = await _orderRepository.GetOrderWithDetails(orderId);
            if (order == null)
            {
                throw new NoSuchEntityException($"Order with ID {orderId} not found.");
            }
            return _mapper.Map<OrderDTO>(order);
        }

        public async Task<ICollection<OrderDTO>> GetOrdersByUserId(int userId)
        {
            var orders = await _orderRepository.GetOrdersByUserId(userId);
            if (orders == null || !orders.Any())
            {
                throw new NoEntriesInCollectionException($"No orders found for user ID {userId}.");
            }
            return _mapper.Map<ICollection<OrderDTO>>(orders);
        }

        public async Task<OrderDTO> UpdateOrderStatus(UpdateOrderStatusDTO updateStatusDTO)
        {
            var order = await _orderRepository.Get(updateStatusDTO.OrderId);
            if (order == null)
            {
                throw new NoSuchEntityException($"Order with ID {updateStatusDTO.OrderId} not found.");
            }

            // You might want to add business logic here to validate status transitions
            // E.g., can't go from "Delivered" back to "Pending" directly.
            order.OrderStatus = updateStatusDTO.NewStatusId;

            var updatedOrder = await _orderRepository.Update(order);
            if (updatedOrder == null)
            {
                throw new Exception("Failed to update order status.");
            }
            var orderWithDetails = await _orderRepository.GetOrderWithDetails(updatedOrder.OrderId);
            return _mapper.Map<OrderDTO>(orderWithDetails);
        }
    }
}
