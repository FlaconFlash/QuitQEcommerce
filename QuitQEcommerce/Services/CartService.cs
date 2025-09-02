using AutoMapper;
using QuitQEcommerce.Exceptions;
using QuitQEcommerce.Interfaces;
using QuitQEcommerce.Models;
using QuitQEcommerce.Models.DTOs.Cart;
using QuitQEcommerce.Models.DTOs.Order;

namespace QuitQEcommerce.Services
{
    public class CartService : ICartService
    {
        private readonly ICartRepository _cartRepository;
        private readonly ICartDetailsRepository _cartDetailsRepository;
        private readonly IProductRepository _productRepository;
        private readonly IOrderRepository _orderRepository;
        private readonly IOrderDetailsRepository _orderDetailsRepository;
        private readonly IUserRepository _userRepository; 
        private readonly IAddressRepository _addressRepository; 
        private readonly IMapper _mapper;

        public CartService(ICartRepository cartRepository,
                           ICartDetailsRepository cartDetailsRepository,
                           IProductRepository productRepository,
                           IOrderRepository orderRepository,
                           IOrderDetailsRepository orderDetailsRepository,
                           IUserRepository userRepository,
                           IAddressRepository addressRepository,
                           IMapper mapper)
        {
            _cartRepository = cartRepository;
            _cartDetailsRepository = cartDetailsRepository;
            _productRepository = productRepository;
            _orderRepository = orderRepository;
            _orderDetailsRepository = orderDetailsRepository;
            _userRepository = userRepository;
            _addressRepository = addressRepository;
            _mapper = mapper;
        }

        public async Task<CartItemDTO> AddToCart(AddToCartDTO addToCartDTO)
        {

            var user = await _userRepository.Get(addToCartDTO.UserId);
            if (user == null) throw new NoSuchEntityException($"User with ID {addToCartDTO.UserId} not found.");
            var product = await _productRepository.Get(addToCartDTO.ProductId);
            if (product == null) throw new ProductNotFoundException($"Product with ID {addToCartDTO.ProductId} not found.");
            if (product.Stock < addToCartDTO.Quantity) throw new OutOfStockException($"Not enough stock for product {product.ProductName}. Available: {product.Stock}");

            var existingCartItem = await _cartRepository.GetCartItemByUserIdAndProductId(addToCartDTO.UserId, addToCartDTO.ProductId);

            if (existingCartItem != null)
            {
                existingCartItem.Quantity += addToCartDTO.Quantity;
                existingCartItem.AddedDate = DateTime.Now;
                var updatedCart = await _cartRepository.Update(existingCartItem);
                var existingCartDetails = await _cartDetailsRepository.GetCartDetailsByCartIdAndProductId(updatedCart.CartId, updatedCart.ProductId);
                if (existingCartDetails != null)
                {
                    existingCartDetails.Quantity = updatedCart.Quantity;
                    existingCartDetails.Price = product.Price;
                    await _cartDetailsRepository.Update(existingCartDetails);
                }
                else
                {
                    await _cartDetailsRepository.Add(new CartDetails
                    {
                        CartId = updatedCart.CartId,
                        ProductId = updatedCart.ProductId,
                        Quantity = updatedCart.Quantity,
                        Price = product.Price
                    });
                }
                return _mapper.Map<CartItemDTO>(updatedCart);
            }
            else
            {
                var cart = _mapper.Map<Cart>(addToCartDTO);
                cart.AddedDate = DateTime.Now;
                var addedCart = await _cartRepository.Add(cart);
                var cartDetails = new CartDetails
                {
                    CartId = addedCart.CartId,
                    ProductId = addedCart.ProductId,
                    Quantity = addedCart.Quantity,
                    Price = product.Price 
                };
                await _cartDetailsRepository.Add(cartDetails);

                addedCart.Product = product; 
                addedCart.CartDetails = new List<CartDetails> { cartDetails };

                return _mapper.Map<CartItemDTO>(addedCart);
            }
        }

        public async Task<CartDTO> GetUserCart(int userId)
        {
            var user = await _userRepository.Get(userId);
            if (user == null) throw new NoSuchEntityException($"User with ID {userId} not found.");

            var cartItems = await _cartRepository.GetCartByUserId(userId);
            if (cartItems == null || !cartItems.Any())
            {
                return new CartDTO { UserId = userId, UserName = user.UserName, Items = new List<CartItemDTO>(), TotalAmount = 0 };
            }

            var cartDTO = new CartDTO
            {
                UserId = userId,
                UserName = user.UserName,
                Items = new List<CartItemDTO>()
            };

            double totalAmount = 0;
            foreach (var cartItem in cartItems)
            {
                var cartDetail = cartItem.CartDetails?.FirstOrDefault(); 
                if (cartDetail != null && cartItem.Product != null)
                {
                    var itemDTO = new CartItemDTO
                    {
                        CartId = cartItem.CartId,
                        ProductId = cartItem.ProductId,
                        ProductName = cartItem.Product.ProductName,
                        ProductThumbnail = cartItem.Product.ThumbnailImage,
                        Quantity = cartItem.Quantity,
                        Price = cartDetail.Price,
                        Subtotal = cartItem.Quantity * cartDetail.Price
                    };
                    cartDTO.Items.Add(itemDTO);
                    totalAmount += itemDTO.Subtotal;
                }
            }
            cartDTO.TotalAmount = totalAmount;

            return cartDTO;
        }

        public async Task<bool> RemoveFromCart(int cartId)
        {

            var cartDetailsToRemove = await _cartDetailsRepository.GetCartDetailsByCartId(cartId);
            foreach (var detail in cartDetailsToRemove)
            {
                await _cartDetailsRepository.Delete(detail.Sino);
            }

            var cart = await _cartRepository.Delete(cartId);
            if (cart == null)
            {
                throw new NoSuchEntityException($"Cart item with ID {cartId} not found.");
            }
            return true;
        }

        public async Task<CartItemDTO> UpdateCartItemQuantity(UpdateCartItemDTO updateCartDTO)
        {
            var cart = await _cartRepository.Get(updateCartDTO.CartId);
            if (cart == null)
            {
                throw new NoSuchEntityException($"Cart item with ID {updateCartDTO.CartId} not found.");
            }

            var product = await _productRepository.Get(cart.ProductId);
            if (product == null) throw new ProductNotFoundException($"Product with ID {cart.ProductId} not found.");
            if (product.Stock < updateCartDTO.Quantity) throw new OutOfStockException($"Not enough stock for product {product.ProductName}. Available: {product.Stock}");

            cart.Quantity = updateCartDTO.Quantity;
            var updatedCart = await _cartRepository.Update(cart);

            var existingCartDetails = await _cartDetailsRepository.GetCartDetailsByCartIdAndProductId(updatedCart.CartId, updatedCart.ProductId);
            if (existingCartDetails != null)
            {
                existingCartDetails.Quantity = updatedCart.Quantity;
                existingCartDetails.Price = product.Price; 
                await _cartDetailsRepository.Update(existingCartDetails);
            }

            updatedCart.Product = product;
            updatedCart.CartDetails = new List<CartDetails> { existingCartDetails }; 

            return _mapper.Map<CartItemDTO>(updatedCart);
        }

        public async Task<OrderDTO> Checkout(CheckoutDTO checkoutDTO)
        {
            var user = await _userRepository.Get(checkoutDTO.UserId);
            if (user == null) throw new NoSuchEntityException($"User with ID {checkoutDTO.UserId} not found.");

            var shippingAddress = await _addressRepository.Get(checkoutDTO.ShippingAddressId);
            if (shippingAddress == null) throw new NoSuchEntityException($"Shipping address with ID {checkoutDTO.ShippingAddressId} not found.");

            var cartItems = await _cartRepository.GetCartByUserId(checkoutDTO.UserId);
            if (cartItems == null || !cartItems.Any())
            {
                throw new NoEntriesInCollectionException("Cart is empty. Cannot checkout.");
            }

            foreach (var cartItem in cartItems)
            {
                if (cartItem.Product == null) 
                {
                    cartItem.Product = await _productRepository.Get(cartItem.ProductId);
                }

                if (cartItem.Product == null)
                {
                    throw new ProductNotFoundException($"Product (ID: {cartItem.ProductId}) in cart not found.");
                }
                if (cartItem.Product.Stock < cartItem.Quantity)
                {
                    throw new OutOfStockException($"Product '{cartItem.Product.ProductName}' is out of stock. Available: {cartItem.Product.Stock}, Requested: {cartItem.Quantity}");
                }
                await _productRepository.DecrementStock(cartItem.ProductId, cartItem.Quantity);
            }


            var order = new Order
            {
                UserId = checkoutDTO.UserId,
                ShippingAddressId = checkoutDTO.ShippingAddressId,
                OrderDate = DateTime.Now,
                OrderStatus = 1 
            };
            var addedOrder = await _orderRepository.Add(order);
            if (addedOrder == null)
            {
                throw new Exception("Failed to create order.");
            }
            foreach (var cartItem in cartItems)
            {
                var cartDetail = cartItem.CartDetails?.FirstOrDefault(); 
                if (cartDetail == null)
                {
                    continue;
                }

                var orderDetail = new OrderDetails
                {
                    OrderId = addedOrder.OrderId,
                    ProductId = cartItem.ProductId,
                    Quantity = cartItem.Quantity,
                    Price = cartDetail.Price 
                };
                await _orderDetailsRepository.Add(orderDetail);
            }

            foreach (var cartItem in cartItems)
            {
                await RemoveFromCart(cartItem.CartId); 
            }
            var orderWithDetails = await _orderRepository.GetOrderWithDetails(addedOrder.OrderId);
            if (orderWithDetails == null)
            {
                throw new Exception("Order created but failed to retrieve details.");
            }
            return _mapper.Map<OrderDTO>(orderWithDetails);
        }

        public async Task<Cart> GetCartItemById(int cartId)
        {
            var cartItem = await _cartRepository.Get(cartId);
            if (cartItem == null)
                throw new NoSuchEntityException($"Cart item with ID {cartId} not found.");
            return cartItem;
        }
    }
}
