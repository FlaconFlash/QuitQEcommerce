using Moq;
using AutoMapper;
using QuitQEcommerce.Interfaces;
using QuitQEcommerce.Models; 
using QuitQEcommerce.Models.DTOs.Seller; 
using QuitQEcommerce.Services; 
using QuitQEcommerce.Exceptions; 

namespace QuitQEcommerce.Tests
{
    public class SellerServiceTests
    {
        private Mock<ISellerRepository> _mockSellerRepository;
        private Mock<IMapper> _mockMapper;
        private SellerService _sellerService;

        [SetUp]
        public void Setup()
        {
            _mockSellerRepository = new Mock<ISellerRepository>();
            _mockMapper = new Mock<IMapper>();
            _sellerService = new SellerService(
                _mockSellerRepository.Object,
                _mockMapper.Object
            );
        }

        [Test]
        public async Task GetSellerProfile_ReturnsSellerProfileDTO_WhenSellerExists()
        {
            // Arrange
            int sellerId = 1;
            var sellerFromRepo = new Seller { SellerId = sellerId, SellerName = "Test Seller", Email = "seller@example.com" };
            var mappedSellerDTO = new SellerProfileDTO { SellerId = sellerId, SellerName = "Test Seller", Email = "seller@example.com" };

            _mockSellerRepository.Setup(repo => repo.Get(sellerId))
                .ReturnsAsync(sellerFromRepo);
            _mockMapper.Setup(mapper => mapper.Map<SellerProfileDTO>(sellerFromRepo))
                .Returns(mappedSellerDTO);

            // Act
            var result = await _sellerService.GetSellerProfile(sellerId);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(sellerId, result.SellerId);
            Assert.AreEqual("Test Seller", result.SellerName);

            _mockSellerRepository.Verify(repo => repo.Get(sellerId), Times.Once);
            _mockMapper.Verify(mapper => mapper.Map<SellerProfileDTO>(sellerFromRepo), Times.Once);

        }

        [Test]
        public async Task GetSellerProfile_ThrowsNoSuchEntityException_WhenSellerDoesNotExist()
        {
            // Arrange
            int sellerId = 999;
            _mockSellerRepository.Setup(repo => repo.Get(sellerId))
                .ReturnsAsync((Seller)null); // Seller not found

            // Act & Assert
            Assert.ThrowsAsync<NoSuchEntityException>(async () => await _sellerService.GetSellerProfile(sellerId));

            _mockSellerRepository.Verify(repo => repo.Get(sellerId), Times.Once);
            _mockMapper.Verify(mapper => mapper.Map<SellerProfileDTO>(It.IsAny<Seller>()), Times.Never);
        }

        [TearDown]
        public void Teardown()
        {
            _mockSellerRepository = null;
            _mockMapper = null;
            // _mockLogger = null; // REMOVED
            _sellerService = null;
        }

    }
}