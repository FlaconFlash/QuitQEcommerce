using AutoMapper;
using Moq;
using QuitQEcommerce.Exceptions;
using QuitQEcommerce.Interfaces;
using QuitQEcommerce.Models;
using QuitQEcommerce.Models.DTOs;
using QuitQEcommerce.Models.DTOs.Product;
using QuitQEcommerce.Services;
using Microsoft.Extensions.Logging;

namespace QuitQEcommerce.Tests
{
    public class ProductServiceTests
    {
        private Mock<IProductRepository> _mockProductRepository;
        private Mock<IProductImagesRepository> _mockProductImagesRepository;
        private Mock<IMapper> _mockMapper;
        private Mock<ILogger<ProductService>> _mockLogger;
        private ProductService _productService;

        [SetUp]
        public void Setup()
        {
            _mockProductRepository = new Mock<IProductRepository>();
            _mockProductImagesRepository = new Mock<IProductImagesRepository>();
            _mockMapper = new Mock<IMapper>();
            _mockLogger = new Mock<ILogger<ProductService>>();
            _productService = new ProductService(
                _mockProductRepository.Object,
                _mockProductImagesRepository.Object,
                _mockMapper.Object,
                _mockLogger.Object
            );
        }

        [Test]
        public async Task SearchProducts_ReturnsPaginatedResponse_WhenProductsExist()
        {
            // Arrange
            var searchRequest = new ProductSearchRequestDTO { PageNumber = 1, PageSize = 2, SearchTerm = "test" };

            var productsFromRepo = new List<Product>
            {
                new Product { ProductId = 1, ProductName = "Test Product 1", Price = 100, Stock = 10, SellerId = 1, CategoryId = 1, ProductStatus = 1 },
                new Product { ProductId = 2, ProductName = "Test Product 2", Price = 150, Stock = 5, SellerId = 1, CategoryId = 1, ProductStatus = 1 }
            };
            int totalCount = 5;

            var paginatedProductsFromRepo = new PaginatedResponseDTO<Product>(
                productsFromRepo,
                totalCount,
                searchRequest.PageNumber,
                searchRequest.PageSize
            );

            _mockProductRepository
                .Setup(repo => repo.SearchProductsPaginated(It.Is<ProductSearchRequestDTO>(r =>
                    r.PageNumber == searchRequest.PageNumber &&
                    r.PageSize == searchRequest.PageSize &&
                    r.SearchTerm == searchRequest.SearchTerm
                )))
                .ReturnsAsync(paginatedProductsFromRepo);

            var mappedProductDTOs = new List<ProductSearchResponseDTO>
            {
                new ProductSearchResponseDTO { ProductId = 1, ProductName = "Test Product 1 DTO", Price = 100 },
                new ProductSearchResponseDTO { ProductId = 2, ProductName = "Test Product 2 DTO", Price = 150 }
            };

            _mockMapper
                .Setup(mapper => mapper.Map<IEnumerable<ProductSearchResponseDTO>>(It.Is<IEnumerable<Product>>(list => list.Count() == productsFromRepo.Count)))
                .Returns(mappedProductDTOs);

            // Act
            var result = await _productService.SearchProducts(searchRequest);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsInstanceOf<PaginatedResponseDTO<ProductSearchResponseDTO>>(result);
            Assert.AreEqual(searchRequest.PageNumber, result.PageNumber);
            Assert.AreEqual(searchRequest.PageSize, result.PageSize);
            Assert.AreEqual(totalCount, result.TotalCount);
            Assert.That(result.Items.Count(), Is.EqualTo(mappedProductDTOs.Count));
            Assert.That(result.Items, Has.Some.Property("ProductId").EqualTo(1));
            Assert.That(result.Items, Has.Some.Property("ProductId").EqualTo(2));

            _mockProductRepository.Verify(repo => repo.SearchProductsPaginated(searchRequest), Times.Once);
            _mockMapper.Verify(mapper => mapper.Map<IEnumerable<ProductSearchResponseDTO>>(productsFromRepo), Times.Once);
        }

        [Test]
        public async Task SearchProducts_ThrowsNoEntriesInCollectionException_WhenNoProductsFound()
        {
            // Arrange
            var searchRequest = new ProductSearchRequestDTO { PageNumber = 1, PageSize = 10, SearchTerm = "nonexistent" };

            var emptyPaginatedResponse = new PaginatedResponseDTO<Product>(
                new List<Product>(),
                0,
                searchRequest.PageNumber,
                searchRequest.PageSize
            );

            _mockProductRepository
                .Setup(repo => repo.SearchProductsPaginated(It.IsAny<ProductSearchRequestDTO>()))
                .ReturnsAsync(emptyPaginatedResponse);

            // Act & Assert
            Assert.ThrowsAsync<NoEntriesInCollectionException>(
                async () => await _productService.SearchProducts(searchRequest)
            );

            _mockProductRepository.Verify(repo => repo.SearchProductsPaginated(searchRequest), Times.Once);
            _mockMapper.Verify(mapper => mapper.Map<IEnumerable<ProductSearchResponseDTO>>(It.IsAny<IEnumerable<Product>>()), Times.Never);
        }

        [TearDown]
        public void Teardown()
        {
            _mockProductRepository = null;
            _mockProductImagesRepository = null;
            _mockMapper = null;
            _mockLogger = null;
            _productService = null;
        }
    }
}