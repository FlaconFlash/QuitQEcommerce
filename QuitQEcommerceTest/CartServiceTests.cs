
using Moq;
using AutoMapper;
using QuitQEcommerce.Interfaces;
using QuitQEcommerce.Models;
using QuitQEcommerce.Models.DTOs.Cart; 
using QuitQEcommerce.Services; 
using QuitQEcommerce.Exceptions; 


namespace QuitQEcommerce.Tests
{
    public class CartServiceTests
    {
        private Mock<ICartRepository> _mockCartRepository;
        private Mock<ICartDetailsRepository> _mockCartDetailsRepository;
        private Mock<IProductRepository> _mockProductRepository;
        private Mock<IUserRepository> _mockUserRepository;
        private Mock<IAddressRepository> _mockAddressRepository;
        private Mock<IOrderRepository> _mockOrderRepository;
        private Mock<IOrderDetailsRepository> _mockOrderDetailsRepository;
        private Mock<IMapper> _mockMapper;
        private CartService _cartService;

        [SetUp]
        public void Setup()
        {
            _mockCartRepository = new Mock<ICartRepository>();
            _mockCartDetailsRepository = new Mock<ICartDetailsRepository>();
            _mockProductRepository = new Mock<IProductRepository>();
            _mockUserRepository = new Mock<IUserRepository>();
            _mockAddressRepository = new Mock<IAddressRepository>();
            _mockOrderRepository = new Mock<IOrderRepository>();
            _mockOrderDetailsRepository = new Mock<IOrderDetailsRepository>();
            _mockMapper = new Mock<IMapper>();

            _cartService = new CartService(
                _mockCartRepository.Object,
                _mockCartDetailsRepository.Object,
                _mockProductRepository.Object,
                _mockOrderRepository.Object,        
                _mockOrderDetailsRepository.Object, 
                _mockUserRepository.Object,         
                _mockAddressRepository.Object,      
                _mockMapper.Object                  
            );
        }

        [Test]
        public async Task AddToCart_AddsNewItem_WhenProductAvailableAndNotInCart()
        {
            // Arrange
            var addToCartDTO = new AddToCartDTO { UserId = 1, ProductId = 101, Quantity = 2 };
            var product = new Product { ProductId = 101, Stock = 5, Price = 50.0 };
            var user = new User { UserId = 1, UserName = "TestUser" };

            var cartEntity = new Cart { CartId = 1, UserId = 1, ProductId = 101, Quantity = 2 };
            var cartDetailsEntity = new CartDetails { Sino = 1, CartId = 1, ProductId = 101, Quantity = 2, Price = product.Price };

            cartEntity.Product = product;
            cartEntity.CartDetails = new List<CartDetails> { cartDetailsEntity };

            var mappedCartItemDTO = new CartItemDTO { CartId = 1, ProductId = 101, Quantity = 2, Price = product.Price, Subtotal = product.Price * 2 };

            _mockUserRepository.Setup(repo => repo.Get(addToCartDTO.UserId))
                               .ReturnsAsync(user);
            _mockProductRepository.Setup(repo => repo.Get(addToCartDTO.ProductId))
                                  .ReturnsAsync(product);
            _mockCartRepository.Setup(repo => repo.GetCartItemByUserIdAndProductId(addToCartDTO.UserId, addToCartDTO.ProductId))
                               .ReturnsAsync((Cart)null);
            _mockCartRepository.Setup(repo => repo.Add(It.IsAny<Cart>()))
                               .ReturnsAsync(cartEntity);
            _mockCartDetailsRepository.Setup(repo => repo.Add(It.IsAny<CartDetails>()))
                                      .ReturnsAsync(cartDetailsEntity);
            _mockMapper.Setup(m => m.Map<Cart>(addToCartDTO)).Returns(cartEntity);
            _mockMapper.Setup(m => m.Map<CartItemDTO>(It.IsAny<Cart>())).Returns(mappedCartItemDTO);


            // Act
            var result = await _cartService.AddToCart(addToCartDTO);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(cartEntity.ProductId, result.ProductId);
            Assert.AreEqual(cartEntity.Quantity, result.Quantity);
            Assert.AreEqual(mappedCartItemDTO.Price, result.Price);
            Assert.AreEqual(mappedCartItemDTO.Subtotal, result.Subtotal);

            _mockUserRepository.Verify(repo => repo.Get(addToCartDTO.UserId), Times.Once);
            _mockProductRepository.Verify(repo => repo.Get(addToCartDTO.ProductId), Times.Once);
            _mockCartRepository.Verify(repo => repo.GetCartItemByUserIdAndProductId(addToCartDTO.UserId, addToCartDTO.ProductId), Times.Once);
            _mockCartRepository.Verify(repo => repo.Add(It.Is<Cart>(c => c.UserId == addToCartDTO.UserId && c.ProductId == addToCartDTO.ProductId && c.Quantity == addToCartDTO.Quantity)), Times.Once);
            _mockCartDetailsRepository.Verify(repo => repo.Add(It.IsAny<CartDetails>()), Times.Once);
            _mockCartRepository.Verify(repo => repo.Update(It.IsAny<Cart>()), Times.Never);
            _mockMapper.Verify(m => m.Map<Cart>(addToCartDTO), Times.Once);
            _mockMapper.Verify(m => m.Map<CartItemDTO>(It.IsAny<Cart>()), Times.Once);
        }

        [Test]
        public async Task AddToCart_UpdatesQuantity_WhenProductAlreadyInCart()
        {
            // Arrange
            var addToCartDTO = new AddToCartDTO { UserId = 1, ProductId = 101, Quantity = 1 };
            var product = new Product { ProductId = 101, Stock = 5, Price = 50.0 };
            var user = new User { UserId = 1, UserName = "TestUser" };

            var existingCartItem = new Cart { CartId = 1, UserId = 1, ProductId = 101, Quantity = 2 };
            var existingCartDetails = new CartDetails { Sino = 1, CartId = 1, ProductId = 101, Quantity = 2, Price = product.Price };
            existingCartItem.Product = product;
            existingCartItem.CartDetails = new List<CartDetails> { existingCartDetails };

            var updatedCartItem = new Cart { CartId = 1, UserId = 1, ProductId = 101, Quantity = 3 };
            var updatedCartDetails = new CartDetails { Sino = 1, CartId = 1, ProductId = 101, Quantity = 3, Price = product.Price };
            updatedCartItem.Product = product;
            updatedCartItem.CartDetails = new List<CartDetails> { updatedCartDetails };

            var mappedCartItemDTO = new CartItemDTO { CartId = 1, ProductId = 101, Quantity = 3, Price = product.Price, Subtotal = product.Price * 3 };

            _mockUserRepository.Setup(repo => repo.Get(addToCartDTO.UserId))
                               .ReturnsAsync(user);
            _mockProductRepository.Setup(repo => repo.Get(addToCartDTO.ProductId))
                                  .ReturnsAsync(product);
            _mockCartRepository.Setup(repo => repo.GetCartItemByUserIdAndProductId(addToCartDTO.UserId, addToCartDTO.ProductId))
                               .ReturnsAsync(existingCartItem);
            _mockCartRepository.Setup(repo => repo.Update(It.IsAny<Cart>()))
                               .ReturnsAsync(updatedCartItem);

            _mockCartDetailsRepository.Setup(repo => repo.GetCartDetailsByCartIdAndProductId(existingCartItem.CartId, existingCartItem.ProductId))
                                      .ReturnsAsync(existingCartDetails);

            _mockCartDetailsRepository.Setup(repo => repo.Update(It.IsAny<CartDetails>()))
                                      .ReturnsAsync(updatedCartDetails);

            _mockMapper.Setup(m => m.Map<CartItemDTO>(It.IsAny<Cart>()))
                       .Returns(mappedCartItemDTO);

            // Act
            var result = await _cartService.AddToCart(addToCartDTO);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(updatedCartItem.ProductId, result.ProductId);
            Assert.AreEqual(updatedCartItem.Quantity, result.Quantity);
            Assert.AreEqual(mappedCartItemDTO.Price, result.Price);
            Assert.AreEqual(mappedCartItemDTO.Subtotal, result.Subtotal);

            _mockUserRepository.Verify(repo => repo.Get(addToCartDTO.UserId), Times.Once);
            _mockProductRepository.Verify(repo => repo.Get(addToCartDTO.ProductId), Times.Once);
            _mockCartRepository.Verify(repo => repo.GetCartItemByUserIdAndProductId(addToCartDTO.UserId, addToCartDTO.ProductId), Times.Once);
            _mockCartRepository.Verify(repo => repo.Add(It.IsAny<Cart>()), Times.Never);
            _mockCartRepository.Verify(repo => repo.Update(It.Is<Cart>(c => c.Quantity == 3)), Times.Once);
            _mockCartDetailsRepository.Verify(repo => repo.GetCartDetailsByCartIdAndProductId(existingCartItem.CartId, existingCartItem.ProductId), Times.Once);
            _mockCartDetailsRepository.Verify(repo => repo.Update(It.IsAny<CartDetails>()), Times.Once);
        }

        [Test]
        public async Task AddToCart_ThrowsProductNotFoundException_WhenProductDoesNotExist()
        {
            // Arrange
            var addToCartDTO = new AddToCartDTO { UserId = 1, ProductId = 999, Quantity = 1 };
            var user = new User { UserId = 1, UserName = "TestUser" };

            _mockUserRepository.Setup(repo => repo.Get(addToCartDTO.UserId)).ReturnsAsync(user);
            _mockProductRepository.Setup(repo => repo.Get(addToCartDTO.ProductId))
                .ReturnsAsync((Product)null);

            // Act & Assert
            Assert.ThrowsAsync<ProductNotFoundException>(async () => await _cartService.AddToCart(addToCartDTO));

            _mockUserRepository.Verify(repo => repo.Get(addToCartDTO.UserId), Times.Once);
            _mockProductRepository.Verify(repo => repo.Get(addToCartDTO.ProductId), Times.Once);
            _mockCartRepository.Verify(repo => repo.GetCartItemByUserIdAndProductId(It.IsAny<int>(), It.IsAny<int>()), Times.Never);
        }

        [Test]
        public async Task AddToCart_ThrowsOutOfStockException_WhenProductOutOfStock()
        {
            // Arrange
            var addToCartDTO = new AddToCartDTO { UserId = 1, ProductId = 101, Quantity = 10 };
            var product = new Product { ProductId = 101, Stock = 5, Price = 50.0 };
            var user = new User { UserId = 1, UserName = "TestUser" };

            _mockUserRepository.Setup(repo => repo.Get(addToCartDTO.UserId)).ReturnsAsync(user);
            _mockProductRepository.Setup(repo => repo.Get(addToCartDTO.ProductId))
                .ReturnsAsync(product);

            // Act & Assert
            Assert.ThrowsAsync<OutOfStockException>(async () => await _cartService.AddToCart(addToCartDTO));

            _mockUserRepository.Verify(repo => repo.Get(addToCartDTO.UserId), Times.Once);
            _mockProductRepository.Verify(repo => repo.Get(addToCartDTO.ProductId), Times.Once);
            _mockCartRepository.Verify(repo => repo.GetCartItemByUserIdAndProductId(It.IsAny<int>(), It.IsAny<int>()), Times.Never);
        }

        [TearDown]
        public void Teardown()
        {
            _mockCartRepository = null;
            _mockCartDetailsRepository = null;
            _mockProductRepository = null;
            _mockUserRepository = null;
            _mockAddressRepository = null;
            _mockOrderRepository = null;
            _mockOrderDetailsRepository = null;
            _mockMapper = null;
            _cartService = null;
        }
    }
}