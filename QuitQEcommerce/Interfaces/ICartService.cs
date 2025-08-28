using QuitQEcommerce.Models;
using QuitQEcommerce.Models.DTOs.Cart;
using QuitQEcommerce.Models.DTOs.Order;


namespace QuitQEcommerce.Interfaces
{
    public interface ICartService
    {
        Task<CartItemDTO> AddToCart(AddToCartDTO addToCartDTO);
        Task<CartItemDTO> UpdateCartItemQuantity(UpdateCartItemDTO updateCartDTO);
        Task<bool> RemoveFromCart(int cartId);
        Task<CartDTO> GetUserCart(int userId);
        Task<OrderDTO> Checkout(CheckoutDTO checkoutDTO);
        Task<Cart> GetCartItemById(int cartId);
    }
}
