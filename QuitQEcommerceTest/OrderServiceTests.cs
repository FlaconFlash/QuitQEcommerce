using NUnit.Framework;
using Moq;
using AutoMapper;
using QuitQEcommerce.Interfaces;
using QuitQEcommerce.Models;
using QuitQEcommerce.Models.DTOs.Order;
using QuitQEcommerce.Services;
using QuitQEcommerce.Exceptions;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

namespace QuitQEcommerce.Tests
{
    public class OrderServiceTests
    {
        private Mock<IOrderRepository> _mockOrderRepository;
        private Mock<IMapper> _mockMapper;
        private Mock<IUserRepository> _mockUserRepository; // New: Added mock for IUserRepository
        private OrderService _orderService;

        [SetUp]
        public void Setup()
        {
            _mockOrderRepository = new Mock<IOrderRepository>();
            _mockMapper = new Mock<IMapper>();
            _mockUserRepository = new Mock<IUserRepository>(); // New: Instantiated mock

            _orderService = new OrderService(
                _mockOrderRepository.Object,
                _mockMapper.Object,
                _mockUserRepository.Object // New: Passed the mock object
            );
        }

        [Test]
        public async Task GetOrderDetails_ReturnsOrderDTO_WhenOrderExists()
        {
            // Arrange
            int orderId = 1;
            var orderFromRepo = new Order { OrderId = orderId, UserId = 1, OrderStatus = 1 };
            orderFromRepo.OrderDetails = new List<OrderDetails>
            {
                new OrderDetails { Product = new Product { ProductName = "Test Product" }, Quantity = 1, Price = 100 }
            };
            var mappedOrderDTO = new OrderDTO { OrderId = orderId, UserId = 1, OrderStatusName = "Pending" };
            mappedOrderDTO.Items = new List<OrderItemDTO>
            {
                new OrderItemDTO { ProductName = "Test Product", Quantity = 1, Price = 100 }
            };

            _mockOrderRepository.Setup(repo => repo.GetOrderWithDetails(orderId))
                                .ReturnsAsync(orderFromRepo);
            _mockMapper.Setup(m => m.Map<OrderDTO>(orderFromRepo))
                       .Returns(mappedOrderDTO);

            // Act
            var result = await _orderService.GetOrderDetails(orderId);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(orderId, result.OrderId);
            Assert.That(result.Items.Count(), Is.EqualTo(1));

            _mockOrderRepository.Verify(repo => repo.GetOrderWithDetails(orderId), Times.Once);
            _mockMapper.Verify(m => m.Map<OrderDTO>(orderFromRepo), Times.Once);
        }

        [Test]
        public async Task GetOrderDetails_ThrowsNoSuchEntityException_WhenOrderDoesNotExist()
        {
            // Arrange
            int orderId = 999;
            _mockOrderRepository.Setup(repo => repo.GetOrderWithDetails(orderId))
                                .ReturnsAsync((Order)null);

            // Act & Assert
            Assert.ThrowsAsync<NoSuchEntityException>(async () => await _orderService.GetOrderDetails(orderId));

            _mockOrderRepository.Verify(repo => repo.GetOrderWithDetails(orderId), Times.Once);
            _mockMapper.Verify(m => m.Map<OrderDTO>(It.IsAny<Order>()), Times.Never);
        }

        [Test]
        public async Task GetOrdersByUserId_ReturnsCollectionOfOrderDTOs_WhenOrdersExist()
        {
            // Arrange
            int userId = 1;
            var ordersFromRepo = new List<Order>
            {
                new Order { OrderId = 1, UserId = userId, OrderStatus = 1 },
                new Order { OrderId = 2, UserId = userId, OrderStatus = 2 }
            };
            var mappedOrderDTOs = new List<OrderDTO>
            {
                new OrderDTO { OrderId = 1, UserId = userId, OrderStatusName = "Pending" },
                new OrderDTO { OrderId = 2, UserId = userId, OrderStatusName = "Processing" }
            };

            _mockOrderRepository.Setup(repo => repo.GetOrdersByUserId(userId))
                                .ReturnsAsync(ordersFromRepo);
            _mockMapper.Setup(m => m.Map<ICollection<OrderDTO>>(ordersFromRepo))
                       .Returns(mappedOrderDTOs);

            // Act
            var result = await _orderService.GetOrdersByUserId(userId);

            // Assert
            Assert.IsNotNull(result);
            Assert.That(result.Count, Is.EqualTo(2));
            Assert.That(result, Has.Some.Property("OrderId").EqualTo(1));

            _mockOrderRepository.Verify(repo => repo.GetOrdersByUserId(userId), Times.Once);
            _mockMapper.Verify(m => m.Map<ICollection<OrderDTO>>(ordersFromRepo), Times.Once);
        }

        [Test]
        public async Task GetOrdersByUserId_ThrowsNoEntriesInCollectionException_WhenNoOrdersFound()
        {
            // Arrange
            int userId = 999;
            _mockOrderRepository.Setup(repo => repo.GetOrdersByUserId(userId))
                                .ReturnsAsync(new List<Order>());

            // Act & Assert
            Assert.ThrowsAsync<NoEntriesInCollectionException>(async () => await _orderService.GetOrdersByUserId(userId));

            _mockOrderRepository.Verify(repo => repo.GetOrdersByUserId(userId), Times.Once);
            _mockMapper.Verify(m => m.Map<ICollection<OrderDTO>>(It.IsAny<List<Order>>()), Times.Never);
        }

        [TearDown]
        public void Teardown()
        {
            _mockOrderRepository = null;
            _mockMapper = null;
            _mockUserRepository = null; // New: Cleared mock object
            _orderService = null;
        }
    }
}