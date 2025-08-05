using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QuitQEcommerce.Exceptions;
using QuitQEcommerce.Interfaces;
using QuitQEcommerce.Models.DTOs.Order;
using System.Security.Claims;
using QuitQEcommerce.Models;

namespace QuitQEcommerce.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // All authenticated users (User, Seller, Admin) can potentially access
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;
        private readonly ILogger<OrderController> _logger;

        public OrderController(IOrderService orderService, ILogger<OrderController> logger)
        {
            _orderService = orderService;
            _logger = logger;
        }

        private int GetUserIdFromToken()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier); // Assuming RefId (UserId or SellerId) is in NameIdentifier
            if (userIdClaim == null)
            {
                throw new Exceptions.UnauthorizedAccessException("User ID claim not found in token.");
            }
            return int.Parse(userIdClaim.Value);
        }

        private string GetUserRoleFromToken()
        {
            return User.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;
        }

        [HttpGet("{orderId}")]
        [ProducesResponseType(typeof(OrderDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status403Forbidden)] // If user/seller tries to access order not belonging to them
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetOrderDetails(int orderId)
        {
            try
            {
                var order = await _orderService.GetOrderDetails(orderId);

                // Role-based access control for viewing orders
                string role = GetUserRoleFromToken();
                int tokenRefId = GetUserIdFromToken(); // This will be UserId for Users, SellerId for Sellers

                if (role == "User" && order.UserId != tokenRefId)
                {
                    _logger.LogWarning("User {TokenRefId} attempted to access order {OrderId} not belonging to them.", tokenRefId, orderId);
                    return StatusCode(StatusCodes.Status403Forbidden, new ErrorModel(403, "You are not authorized to view this order."));
                }
                else if (role == "Seller")
                {
                    // For sellers, need to check if any product in the order belongs to this seller
                    bool isSellerOfAnyProductInOrder = order.Items.Any(item => item.SellerId == tokenRefId); // Assuming SellerId is part of OrderItemDTO
                    if (!isSellerOfAnyProductInOrder)
                    {
                        _logger.LogWarning("Seller {TokenRefId} attempted to access order {OrderId} which does not contain their products.", tokenRefId, orderId);
                        return StatusCode(StatusCodes.Status403Forbidden, new ErrorModel(403, "You are not authorized to view this order as it does not contain products from your store."));
                    }
                }
                else if (role == "Admin")
                {
                    // Admins can view any order
                    _logger.LogInformation("Admin user {AdminUsername} accessing order details for ID {OrderId}.", User.Identity?.Name, orderId);
                }
                else
                {
                    // Should not happen if [Authorize] is effective and roles are well-defined
                    return StatusCode(StatusCodes.Status403Forbidden, new ErrorModel(403, "Access forbidden for your role."));
                }

                return Ok(order);
            }
            catch (NoSuchEntityException nsee)
            {
                _logger.LogWarning(nsee, "Order with ID {OrderId} not found.", orderId);
                return NotFound(new ErrorModel(404, nsee.Message));
            }
            catch (Exceptions.UnauthorizedAccessException uae)
            {
                _logger.LogError(uae, "Authorization error while getting order details for ID {OrderId}.", orderId);
                return StatusCode(StatusCodes.Status401Unauthorized, new ErrorModel(401, uae.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred while getting order details for ID {OrderId}.", orderId);
                return StatusCode(StatusCodes.Status500InternalServerError, new ErrorModel(500, "An unexpected error occurred. Please try again later."));
            }
        }

        [HttpGet("user/{userId}")]
        [ProducesResponseType(typeof(ICollection<OrderDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetOrdersByUserId(int userId)
        {
            try
            {
                // Ensure user only retrieves their own orders
                string role = GetUserRoleFromToken();
                int tokenRefId = GetUserIdFromToken();

                if (role == "User" && tokenRefId != userId)
                {
                    _logger.LogWarning("User {TokenRefId} attempted to retrieve orders for another user {RequestedUserId}.", tokenRefId, userId);
                    return StatusCode(StatusCodes.Status403Forbidden, new ErrorModel(403, "You are not authorized to view orders of another user."));
                }
                else if (role == "Admin")
                {
                    _logger.LogInformation("Admin user {AdminUsername} retrieving orders for user ID {UserId}.", User.Identity?.Name, userId);
                }
                else if (role == "Seller")
                {
                    // Sellers generally don't view orders by user ID directly, but rather orders containing their products.
                    // This endpoint is primarily for users. Sellers would use a different endpoint like GetSellerOrders.
                    // For now, if a seller tries to access this, it might be an invalid request.
                    _logger.LogWarning("Seller {TokenRefId} attempted to access GetOrdersByUserId for user {RequestedUserId}. This endpoint is typically for users/admins.", tokenRefId, userId);
                    return StatusCode(StatusCodes.Status403Forbidden, new ErrorModel(403, "Sellers are not authorized to use this endpoint to view user orders directly."));
                }

                var orders = await _orderService.GetOrdersByUserId(userId);
                return Ok(orders);
            }
            catch (NoEntriesInCollectionException neice)
            {
                _logger.LogInformation(neice, "No orders found for user ID {UserId}.", userId);
                return NotFound(new ErrorModel(404, neice.Message));
            }
            catch (Exceptions.UnauthorizedAccessException uae)
            {
                _logger.LogError(uae, "Authorization error while getting orders for user ID {UserId}.", userId);
                return StatusCode(StatusCodes.Status401Unauthorized, new ErrorModel(401, uae.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred while getting orders for user ID {UserId}.", userId);
                return StatusCode(StatusCodes.Status500InternalServerError, new ErrorModel(500, "An unexpected error occurred. Please try again later."));
            }
        }

        [HttpPut("status")]
        [Authorize(Roles = "Seller,Admin")] // Only sellers and admins can update order status
        [ProducesResponseType(typeof(OrderDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateOrderStatus([FromBody] UpdateOrderStatusDTO updateStatusDTO)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var orderToUpdate = await _orderService.GetOrderDetails(updateStatusDTO.OrderId);

                // Role-based access control for updating order status
                string role = GetUserRoleFromToken();
                int tokenRefId = GetUserIdFromToken();

                if (role == "Seller")
                {
                    // Seller can only update status if the order contains their products
                    bool isSellerOfAnyProductInOrder = orderToUpdate.Items.Any(item => item.SellerId == tokenRefId);
                    if (!isSellerOfAnyProductInOrder)
                    {
                        _logger.LogWarning("Seller {TokenRefId} attempted to update status of order {OrderId} which does not contain their products.", tokenRefId, updateStatusDTO.OrderId);
                        return StatusCode(StatusCodes.Status403Forbidden, new ErrorModel(403, "You are not authorized to update the status of this order as it does not contain products from your store."));
                    }
                }
                else if (role == "Admin")
                {
                    _logger.LogInformation("Admin user {AdminUsername} updating status for order ID {OrderId} to {NewStatusId}.", User.Identity?.Name, updateStatusDTO.OrderId, updateStatusDTO.NewStatusId);
                }
                else
                {
                    return StatusCode(StatusCodes.Status403Forbidden, new ErrorModel(403, "Only sellers and administrators are authorized to update order status."));
                }

                var updatedOrder = await _orderService.UpdateOrderStatus(updateStatusDTO);
                return Ok(updatedOrder);
            }
            catch (NoSuchEntityException nsee)
            {
                _logger.LogWarning(nsee, "Order with ID {OrderId} not found for status update.", updateStatusDTO.OrderId);
                return NotFound(new ErrorModel(404, nsee.Message));
            }
            catch (Exceptions.UnauthorizedAccessException uae)
            {
                _logger.LogError(uae, "Authorization error during UpdateOrderStatus for order ID {OrderId}.", updateStatusDTO.OrderId);
                return StatusCode(StatusCodes.Status401Unauthorized, new ErrorModel(401, uae.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred during UpdateOrderStatus for order ID {OrderId}.", updateStatusDTO.OrderId);
                return StatusCode(StatusCodes.Status500InternalServerError, new ErrorModel(500, "An unexpected error occurred. Please try again later."));
            }
        }
    }
}