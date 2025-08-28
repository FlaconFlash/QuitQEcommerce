using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QuitQEcommerce.Exceptions;
using QuitQEcommerce.Interfaces;
using QuitQEcommerce.Models.DTOs.Order;
using System.Security.Claims;
using QuitQEcommerce.Models;
using Microsoft.Extensions.Logging;
using System.Linq;
using System.Collections.Generic;
using System;

namespace QuitQEcommerce.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "User,Buyer,Admin,Seller")]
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
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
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
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetOrderDetails(int orderId)
        {
            try
            {
                var order = await _orderService.GetOrderDetails(orderId);
                string role = GetUserRoleFromToken();
                int tokenRefId = GetUserIdFromToken();
                bool hasPermission = false;

                if (role == "Admin")
                {
                    hasPermission = true;
                }
                else if (role == "User" || role == "Buyer")
                {
                    if (order.UserId == tokenRefId)
                    {
                        hasPermission = true;
                    }
                }
                else if (role == "Seller")
                {
                    bool isSellerOfAnyProductInOrder = order.Items.Any(item => item.SellerId == tokenRefId);
                    if (isSellerOfAnyProductInOrder)
                    {
                        hasPermission = true;
                    }
                }

                if (!hasPermission)
                {
                    _logger.LogWarning("Access denied for role {Role} (ID: {TokenRefId}) to order {OrderId}.", role, tokenRefId, orderId);
                    return StatusCode(StatusCodes.Status403Forbidden, new ErrorModel(403, "You are not authorized to view this order."));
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
                string role = GetUserRoleFromToken();
                int tokenRefId = GetUserIdFromToken();
                bool hasPermission = false;

                if (role == "Admin")
                {
                    hasPermission = true;
                }
                else if (tokenRefId == userId)
                {
                    hasPermission = true;
                }

                if (!hasPermission)
                {
                    _logger.LogWarning("Access denied for role {Role} (ID: {TokenRefId}) to view orders for user {UserId}.", role, tokenRefId, userId);
                    return StatusCode(StatusCodes.Status403Forbidden, new ErrorModel(403, "You are not authorized to view orders of another user."));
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

        [HttpGet("seller-products/{sellerId}")]
        [Authorize(Roles = "Seller,Admin")]
        [ProducesResponseType(typeof(ICollection<OrderDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetOrdersBySellerId(int sellerId)
        {
            try
            {
                string role = GetUserRoleFromToken();
                int tokenRefId = GetUserIdFromToken();

                if (role == "Seller" && tokenRefId != sellerId)
                {
                    _logger.LogWarning("Seller {TokenRefId} attempted to access orders of another seller {SellerId}.", tokenRefId, sellerId);
                    return StatusCode(StatusCodes.Status403Forbidden, new ErrorModel(403, "You are not authorized to view orders of another seller."));
                }

                var orders = await _orderService.GetOrdersBySellerId(sellerId);
                return Ok(orders);
            }
            catch (NoEntriesInCollectionException neice)
            {
                _logger.LogInformation(neice, "No orders found for seller ID {SellerId}.", sellerId);
                return NotFound(new ErrorModel(404, neice.Message));
            }
            catch (Exceptions.UnauthorizedAccessException uae)
            {
                _logger.LogError(uae, "Authorization error while getting orders for seller ID {SellerId}.", sellerId);
                return StatusCode(StatusCodes.Status401Unauthorized, new ErrorModel(401, uae.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred while getting orders for seller ID {SellerId}.", sellerId);
                return StatusCode(StatusCodes.Status500InternalServerError, new ErrorModel(500, "An unexpected error occurred. Please try again later."));
            }
        }

        [HttpPut("status")]
        [Authorize(Roles = "Seller,Admin")]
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
                string role = GetUserRoleFromToken();
                int tokenRefId = GetUserIdFromToken();
                bool hasPermission = false;

                if (role == "Seller")
                {
                    bool isSellerOfAnyProductInOrder = orderToUpdate.Items.Any(item => item.SellerId == tokenRefId);
                    if (isSellerOfAnyProductInOrder)
                    {
                        hasPermission = true;
                    }
                }
                else if (role == "Admin")
                {
                    _logger.LogInformation("Admin user {AdminUsername} updating status for order ID {OrderId} to {NewStatusId}.", User.Identity?.Name, updateStatusDTO.OrderId, updateStatusDTO.NewStatusId);
                    hasPermission = true;
                }

                if (!hasPermission)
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

        [HttpDelete("cancel/{orderId}")]
        [Authorize(Roles = "User,Buyer,Admin")]
        public async Task<IActionResult> CancelOrder(int orderId)
        {
            try
            {
                string role = GetUserRoleFromToken();
                int tokenRefId = GetUserIdFromToken();

                var cancelledOrder = await _orderService.CancelOrder(orderId, tokenRefId, role);
                _logger.LogInformation("Order {OrderId} was successfully cancelled by {Role} {TokenRefId}.", orderId, role, tokenRefId);
                return Ok(cancelledOrder);
            }
            catch (NoSuchEntityException nsee)
            {
                _logger.LogWarning(nsee, "Attempted to cancel a non-existent order with ID {OrderId}.", orderId);
                return NotFound(new ErrorModel(404, nsee.Message));
            }
            catch (InvalidOperationException ioe)
            {
                _logger.LogWarning(ioe, "Failed to cancel order {OrderId} due to invalid state.", orderId);
                return BadRequest(new ErrorModel(400, ioe.Message));
            }
            catch (Exceptions.UnauthorizedAccessException uae)
            {
                _logger.LogError(uae, "Authorization error while cancelling order {OrderId}.", orderId);
                return StatusCode(StatusCodes.Status403Forbidden, new ErrorModel(403, uae.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred while cancelling order {OrderId}.", orderId);
                return StatusCode(StatusCodes.Status500InternalServerError, new ErrorModel(500, "An unexpected error occurred. Please try again later."));
            }
        }
    }
}