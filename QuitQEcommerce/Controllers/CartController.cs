using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QuitQEcommerce.Exceptions;
using QuitQEcommerce.Interfaces;
using QuitQEcommerce.Models.DTOs.Cart;
using QuitQEcommerce.Models.DTOs.Order;
using System.Security.Claims;
using QuitQEcommerce.Models;

namespace QuitQEcommerce.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "User,Buyer")]
    public class CartController : ControllerBase
    {
        private readonly ICartService _cartService;
        private readonly ILogger<CartController> _logger;
        private readonly IOrderService _orderService; // Added IOrderService

        public CartController(ICartService cartService, ILogger<CartController> logger, IOrderService orderService)
        {
            _cartService = cartService;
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

        [HttpPost("add")]
        [ProducesResponseType(typeof(CartItemDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status403Forbidden)] // If UserId in DTO doesn't match token
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status404NotFound)] // Product not found
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status409Conflict)] // Out of stock
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddToCart([FromBody] AddToCartDTO addToCartDTO)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var tokenUserId = GetUserIdFromToken();
                if (tokenUserId != addToCartDTO.UserId)
                {
                    _logger.LogWarning("User {TokenUserId} attempted to add item to another user's cart {RequestedUserId}.", tokenUserId, addToCartDTO.UserId);
                    return StatusCode(StatusCodes.Status403Forbidden, new ErrorModel(403, "You are not authorized to modify another user's cart."));
                }

                var cartItem = await _cartService.AddToCart(addToCartDTO);
                return Ok(cartItem);
            }
            catch (ProductNotFoundException pnfe)
            {
                _logger.LogWarning(pnfe, "Product not found when adding to cart. ProductId: {ProductId}", addToCartDTO.ProductId);
                return NotFound(new ErrorModel(404, pnfe.Message));
            }
            catch (OutOfStockException oose)
            {
                _logger.LogWarning(oose, "Out of stock when adding to cart. ProductId: {ProductId}", addToCartDTO.ProductId);
                return Conflict(new ErrorModel(409, oose.Message));
            }
            catch (Exceptions.UnauthorizedAccessException uae)
            {
                _logger.LogError(uae, "Authorization error during AddToCart for user ID {UserId}.", addToCartDTO.UserId);
                return StatusCode(StatusCodes.Status401Unauthorized, new ErrorModel(401, uae.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred during AddToCart for user ID {UserId}.", addToCartDTO.UserId);
                return StatusCode(StatusCodes.Status500InternalServerError, new ErrorModel(500, "An unexpected error occurred. Please try again later."));
            }
        }

        [HttpGet]
        [ProducesResponseType(typeof(CartDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetUserCart()
        {
            try
            {
                var tokenUserId = GetUserIdFromToken();
                var cart = await _cartService.GetUserCart(tokenUserId);
                return Ok(cart);
            }
            catch (NoSuchEntityException nsee)
            {
                _logger.LogWarning(nsee, "User with ID {UserId} not found when getting cart.", nsee.Message);
                return NotFound(new ErrorModel(404, nsee.Message));
            }
            catch (NoEntriesInCollectionException neice)
            {
                _logger.LogInformation(neice, "Cart is empty for user ID.");
                return NotFound(new ErrorModel(404, neice.Message));
            }
            catch (Exceptions.UnauthorizedAccessException uae)
            {
                _logger.LogError(uae, "Authorization error during GetUserCart.");
                return StatusCode(StatusCodes.Status401Unauthorized, new ErrorModel(401, uae.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred during GetUserCart.");
                return StatusCode(StatusCodes.Status500InternalServerError, new ErrorModel(500, "An unexpected error occurred. Please try again later."));
            }
        }

        [HttpDelete("remove/{cartId}")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> RemoveFromCart(int cartId)
        {
            try
            {
                var tokenUserId = GetUserIdFromToken();
                var cartItem = await _cartService.GetCartItemById(cartId);
                if (cartItem == null)
                    return NotFound(new ErrorModel(404, "Cart item not found."));
                if (cartItem.UserId != tokenUserId)
                    return StatusCode(StatusCodes.Status403Forbidden, new ErrorModel(403, "You are not authorized to remove this cart item."));

                var result = await _cartService.RemoveFromCart(cartId);
                if (!result)
                {
                    _logger.LogWarning("Cart item with ID {CartId} was not removed.", cartId);
                    return StatusCode(StatusCodes.Status500InternalServerError, new ErrorModel(500, "Failed to remove item from cart."));
                }
                return Ok(result);
            }
            catch (NoSuchEntityException nsee)
            {
                _logger.LogWarning(nsee, "Cart item with ID {CartId} not found for removal.", cartId);
                return NotFound(new ErrorModel(404, nsee.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred during RemoveFromCart for cart ID {CartId}.", cartId);
                return StatusCode(StatusCodes.Status500InternalServerError, new ErrorModel(500, "An unexpected error occurred. Please try again later."));
            }
        }

        [HttpPut("update")]
        [ProducesResponseType(typeof(CartItemDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateCartItemQuantity([FromBody] UpdateCartItemDTO updateCartDTO)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var tokenUserId = GetUserIdFromToken();
                var cartItem = await _cartService.GetCartItemById(updateCartDTO.CartId);
                if (cartItem == null)
                    return NotFound(new ErrorModel(404, "Cart item not found."));
                if (cartItem.UserId != tokenUserId)
                    return StatusCode(StatusCodes.Status403Forbidden, new ErrorModel(403, "You are not authorized to update this cart item."));

                var updatedCartItem = await _cartService.UpdateCartItemQuantity(updateCartDTO);
                return Ok(updatedCartItem);
            }
            catch (NoSuchEntityException nsee)
            {
                _logger.LogWarning(nsee, "Cart item with ID {CartId} not found for update.", updateCartDTO.CartId);
                return NotFound(new ErrorModel(404, nsee.Message));
            }
            catch (ProductNotFoundException pnfe)
            {
                _logger.LogWarning(pnfe, "Product for cart item update not found. CartId: {CartId}", updateCartDTO.CartId);
                return NotFound(new ErrorModel(404, pnfe.Message));
            }
            catch (OutOfStockException oose)
            {
                _logger.LogWarning(oose, "Out of stock when updating cart item. CartId: {CartId}", updateCartDTO.CartId);
                return Conflict(new ErrorModel(409, oose.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred during UpdateCartItemQuantity for cart ID {CartId}.", updateCartDTO.CartId);
                return StatusCode(StatusCodes.Status500InternalServerError, new ErrorModel(500, "An unexpected error occurred. Please try again later."));
            }
        }

        [HttpPost("checkout")]
        [ProducesResponseType(typeof(OrderDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Checkout([FromBody] CheckoutDTO checkoutDTO)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var tokenUserId = GetUserIdFromToken();
                checkoutDTO.UserId = tokenUserId; // Always use the user ID from the token

                var order = await _cartService.Checkout(checkoutDTO);
                return Ok(order);
            }
            catch (NoSuchEntityException nsee)
            {
                _logger.LogWarning(nsee, "User or Shipping Address not found during checkout for user ID {UserId}.", checkoutDTO.UserId);
                return NotFound(new ErrorModel(404, nsee.Message));
            }
            catch (NoEntriesInCollectionException neice)
            {
                _logger.LogWarning(neice, "Cart is empty during checkout for user ID {UserId}.", checkoutDTO.UserId);
                return Conflict(new ErrorModel(409, neice.Message));
            }
            catch (ProductNotFoundException pnfe)
            {
                _logger.LogWarning(pnfe, "Product not found during checkout for user ID {UserId}.", checkoutDTO.UserId);
                return Conflict(new ErrorModel(409, pnfe.Message));
            }
            catch (OutOfStockException oose)
            {
                _logger.LogWarning(oose, "Out of stock during checkout for user ID {UserId}.", checkoutDTO.UserId);
                return Conflict(new ErrorModel(409, oose.Message));
            }
            catch (Exceptions.UnauthorizedAccessException uae)
            {
                _logger.LogError(uae, "Authorization error during checkout for user ID {UserId}.", checkoutDTO.UserId);
                return StatusCode(StatusCodes.Status401Unauthorized, new ErrorModel(401, uae.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred during checkout for user ID {UserId}.", checkoutDTO.UserId);
                return StatusCode(StatusCodes.Status500InternalServerError, new ErrorModel(500, "An unexpected error occurred. Please try again later."));
            }
        }
    }
}