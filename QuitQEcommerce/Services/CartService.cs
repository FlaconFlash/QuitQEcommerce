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
        private readonly IUserRepository _userRepository; // To check if user exists
        private readonly IAddressRepository _addressRepository; // To check if address exists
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
            // First, check if the user specified in the DTO actually exists.
            var user = await _userRepository.Get(addToCartDTO.UserId);
            if (user == null) throw new NoSuchEntityException($"User with ID {addToCartDTO.UserId} not found.");
            // retrieve the product details using the ProductId
            var product = await _productRepository.Get(addToCartDTO.ProductId);
            if (product == null) throw new ProductNotFoundException($"Product with ID {addToCartDTO.ProductId} not found.");
            // Check if there's enough stock for the requested quantity.
    
            if (product.Stock < addToCartDTO.Quantity) throw new OutOfStockException($"Not enough stock for product {product.ProductName}. Available: {product.Stock}");

            var existingCartItem = await _cartRepository.GetCartItemByUserIdAndProductId(addToCartDTO.UserId, addToCartDTO.ProductId);

            if (existingCartItem != null)
            {
                // Update existing item
                existingCartItem.Quantity += addToCartDTO.Quantity;
                existingCartItem.AddedDate = DateTime.Now;
                var updatedCart = await _cartRepository.Update(existingCartItem);

                // Update CartDetails
                var existingCartDetails = await _cartDetailsRepository.GetCartDetailsByCartIdAndProductId(updatedCart.CartId, updatedCart.ProductId);
                if (existingCartDetails != null)
                {
                    existingCartDetails.Quantity = updatedCart.Quantity;
                    existingCartDetails.Price = product.Price; // Update price to current product price
                    await _cartDetailsRepository.Update(existingCartDetails);
                }
                else
                {
                    // This scenario should ideally not happen if logic is tight, but handle defensive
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
                // Add new item
                var cart = _mapper.Map<Cart>(addToCartDTO);
                cart.AddedDate = DateTime.Now;
                var addedCart = await _cartRepository.Add(cart);

                // Add to CartDetails
                var cartDetails = new CartDetails
                {
                    CartId = addedCart.CartId,
                    ProductId = addedCart.ProductId,
                    Quantity = addedCart.Quantity,
                    Price = product.Price // Capture product price at the time of adding to cart
                };
                await _cartDetailsRepository.Add(cartDetails);

                addedCart.Product = product; // Attach product for mapping
                addedCart.CartDetails = new List<CartDetails> { cartDetails }; // Attach for mapping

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

            // Manually populate CartDTO from cartItems and their related product/cartdetails
            var cartDTO = new CartDTO
            {
                UserId = userId,
                UserName = user.UserName,
                Items = new List<CartItemDTO>()
            };

            double totalAmount = 0;
            foreach (var cartItem in cartItems)
            {
                var cartDetail = cartItem.CartDetails?.FirstOrDefault(); // Assuming one CartDetail per Cart entry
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
            // First remove CartDetails associated with this Cart entry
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

            // Update CartDetails
            var existingCartDetails = await _cartDetailsRepository.GetCartDetailsByCartIdAndProductId(updatedCart.CartId, updatedCart.ProductId);
            if (existingCartDetails != null)
            {
                existingCartDetails.Quantity = updatedCart.Quantity;
                existingCartDetails.Price = product.Price; // Update price to current product price
                await _cartDetailsRepository.Update(existingCartDetails);
            }
            // else: This should not happen if CartDetails is always created with Cart.

            updatedCart.Product = product; // Attach product for mapping
            updatedCart.CartDetails = new List<CartDetails> { existingCartDetails }; // Attach for mapping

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

            // Step 1: Check stock for all items and decrement
            foreach (var cartItem in cartItems)
            {
                if (cartItem.Product == null) // This should be pre-loaded by repository, but defensive check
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
                // Decrement stock in database
                await _productRepository.DecrementStock(cartItem.ProductId, cartItem.Quantity);
            }

            // Step 2: Create a new Order
            var order = new Order
            {
                UserId = checkoutDTO.UserId,
                ShippingAddressId = checkoutDTO.ShippingAddressId,
                OrderDate = DateTime.Now,
                OrderStatus = 1 // Default to 'Pending' status (from OrderStatusMaster seed data)
            };
            var addedOrder = await _orderRepository.Add(order);
            if (addedOrder == null)
            {
                throw new Exception("Failed to create order.");
            }

            // Step 3: Populate OrderDetails from CartItems
            foreach (var cartItem in cartItems)
            {
                var cartDetail = cartItem.CartDetails?.FirstOrDefault(); // Assuming one CartDetail per Cart entry
                if (cartDetail == null)
                {
                    // This indicates an inconsistency, should not happen
                    continue;
                }

                var orderDetail = new OrderDetails
                {
                    OrderId = addedOrder.OrderId,
                    ProductId = cartItem.ProductId,
                    Quantity = cartItem.Quantity,
                    Price = cartDetail.Price // Use the price from CartDetails
                };
                await _orderDetailsRepository.Add(orderDetail);
            }

            // Step 4: Clear the user's cart
            foreach (var cartItem in cartItems)
            {
                await RemoveFromCart(cartItem.CartId); // This also removes CartDetails
            }

            // Step 5: Return the created order details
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
