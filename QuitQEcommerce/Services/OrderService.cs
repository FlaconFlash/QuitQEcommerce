using AutoMapper;
using QuitQEcommerce.Exceptions;
using QuitQEcommerce.Interfaces;
using QuitQEcommerce.Models.DTOs.Order;
using QuitQEcommerce.Models;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
namespace QuitQEcommerce.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IMapper _mapper;
        private readonly IUserRepository _userRepository;
        public OrderService(IOrderRepository orderRepository, IMapper mapper, IUserRepository userRepository)
        {
            _orderRepository = orderRepository;
            _mapper = mapper;
            _userRepository = userRepository;
        }
        public async Task<OrderDTO> GetOrderDetails(int orderId)
        {
            var order = await _orderRepository.GetOrderWithDetails(orderId);
            if (order == null)
            {
                throw new NoSuchEntityException($"Order with ID {orderId} not found.");
            }
            // Manual mapping to ensure nested properties are populated
            var orderDTO = _mapper.Map<OrderDTO>(order);
            if (order.OrderStatusMaster != null)
            {
                orderDTO.OrderStatusName = order.OrderStatusMaster.StatusName;
            }
            if (order.ShippingAddress != null)
            {
                orderDTO.ShippingAddressDetails = $"{order.ShippingAddress.DoorNumber} {order.ShippingAddress.StreetName}, {order.ShippingAddress.CityMaster?.CityName}, {order.ShippingAddress.Zipcode}";
            }
            return orderDTO;
        }
        public async Task<ICollection<OrderDTO>> GetOrdersByUserId(int userId)
        {
            var orders = await _orderRepository.GetOrdersByUserId(userId);
            if (orders == null || !orders.Any())
            {
                throw new NoEntriesInCollectionException($"No orders found for user ID {userId}.");
            }
            // Manual mapping to ensure nested properties are populated
            var orderDTOs = new List<OrderDTO>();
            foreach (var order in orders)
            {
                var orderDTO = _mapper.Map<OrderDTO>(order);
                if (order.OrderStatusMaster != null)
                {
                    orderDTO.OrderStatusName = order.OrderStatusMaster.StatusName;
                }
                if (order.ShippingAddress != null)
                {
                    orderDTO.ShippingAddressDetails = $"{order.ShippingAddress.DoorNumber} {order.ShippingAddress.StreetName}, {order.ShippingAddress.CityMaster?.CityName}, {order.ShippingAddress.Zipcode}";
                }
                orderDTOs.Add(orderDTO);
            }
            return orderDTOs;
        }
        public async Task<ICollection<OrderDTO>> GetOrdersBySellerId(int sellerId)
        {
            var ordersForSeller = await _orderRepository.GetOrdersBySellerId(sellerId);
            if (!ordersForSeller.Any())
            {
                throw new NoEntriesInCollectionException($"No orders found for seller ID {sellerId}.");
            }
            var orderDTOs = new List<OrderDTO>();
            foreach (var order in ordersForSeller)
            {
                var orderDTO = _mapper.Map<OrderDTO>(order);
                if (order.OrderStatusMaster != null)
                {
                    orderDTO.OrderStatusName = order.OrderStatusMaster.StatusName;
                }
                if (order.ShippingAddress != null)
                {
                    orderDTO.ShippingAddressDetails = $"{order.ShippingAddress.DoorNumber} {order.ShippingAddress.StreetName}, {order.ShippingAddress.CityMaster?.CityName}, {order.ShippingAddress.Zipcode}";
                }
                orderDTOs.Add(orderDTO);
            }
            return orderDTOs;
        }
        public async Task<OrderDTO> UpdateOrderStatus(UpdateOrderStatusDTO updateStatusDTO)
        {
            var order = await _orderRepository.Get(updateStatusDTO.OrderId);
            if (order == null)
            {
                throw new NoSuchEntityException($"Order with ID {updateStatusDTO.OrderId} not found.");
            }
            order.OrderStatus = updateStatusDTO.NewStatusId;
            var updatedOrder = await _orderRepository.Update(order);
            if (updatedOrder == null)
            {
                throw new Exception("Failed to update order status.");
            }
            var orderWithDetails = await _orderRepository.GetOrderWithDetails(updatedOrder.OrderId);
            var orderDTO = _mapper.Map<OrderDTO>(orderWithDetails);
            if (orderWithDetails.OrderStatusMaster != null)
            {
                orderDTO.OrderStatusName = orderWithDetails.OrderStatusMaster.StatusName;
            }
            if (orderWithDetails.ShippingAddress != null)
            {
                orderDTO.ShippingAddressDetails = $"{orderWithDetails.ShippingAddress.DoorNumber} {orderWithDetails.ShippingAddress.StreetName}, {orderWithDetails.ShippingAddress.CityMaster?.CityName}, {orderWithDetails.ShippingAddress.Zipcode}";
            }
            return orderDTO;
        }

        public async Task<OrderDTO> CancelOrder(int orderId, int userId, string userRole)
        {
            var orderToCancel = await _orderRepository.Get(orderId);
            if (orderToCancel == null)
            {
                throw new NoSuchEntityException($"Order with ID {orderId} not found.");
            }

            // Define the status IDs for 'Pending', 'Processing', and 'Cancelled'
            const int pendingStatusId = 1;
            const int processingStatusId = 2; // Assuming Processing is statusId 2 from your other code
            const int cancelledStatusId = 5;  // Assuming Cancelled is statusId 5 from your other code

            // Authorization logic:
            // 1. Admins can cancel any order.
            // 2. Users/Buyers can only cancel their own orders.
            // 3. Sellers cannot cancel orders.
            if (userRole == "Admin")
            {
                // Admin is authorized, proceed to status check
            }
            else if ((userRole == "User" || userRole == "Buyer"))
            {
                if (orderToCancel.UserId != userId)
                {
                    throw new System.UnauthorizedAccessException("You are not authorized to cancel this order.");
                }
            }
            else
            {
                // Any other role, including 'Seller', is not authorized.
                throw new System.UnauthorizedAccessException("You are not authorized to cancel this order.");
            }

            // Status check: Only allow cancellation if the order is in a 'Pending' or 'Processing' state.
            if (orderToCancel.OrderStatus != pendingStatusId && orderToCancel.OrderStatus != processingStatusId)
            {
                throw new InvalidOperationException("This order cannot be cancelled as it is no longer in a pending or processing state.");
            }

            // Proceed with cancellation
            orderToCancel.OrderStatus = cancelledStatusId;
            var cancelledOrder = await _orderRepository.Update(orderToCancel);

            if (cancelledOrder == null)
            {
                throw new Exception("Failed to cancel the order.");
            }

            var orderWithDetails = await _orderRepository.GetOrderWithDetails(cancelledOrder.OrderId);
            var orderDTO = _mapper.Map<OrderDTO>(orderWithDetails);

            if (orderWithDetails.OrderStatusMaster != null)
            {
                orderDTO.OrderStatusName = orderWithDetails.OrderStatusMaster.StatusName;
            }
            if (orderWithDetails.ShippingAddress != null)
            {
                orderDTO.ShippingAddressDetails = $"{orderWithDetails.ShippingAddress.DoorNumber} {orderWithDetails.ShippingAddress.StreetName}, {orderWithDetails.ShippingAddress.CityMaster?.CityName}, {orderWithDetails.ShippingAddress.Zipcode}";
            }

            return orderDTO;
        }
    }
}