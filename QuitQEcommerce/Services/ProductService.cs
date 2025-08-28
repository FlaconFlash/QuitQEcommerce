// C:\Users\visha\OneDrive\Desktop\DotNet\Project\QuitQEcommerceSolution\QuitQEcommerce\Services\ProductService.cs
using AutoMapper;
using Microsoft.Extensions.Logging;
using QuitQEcommerce.Exceptions;
using QuitQEcommerce.Interfaces;
using QuitQEcommerce.Models;
using QuitQEcommerce.Models.DTOs;
using QuitQEcommerce.Models.DTOs.Common;
using QuitQEcommerce.Models.DTOs.Product;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace QuitQEcommerce.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;
        private readonly IProductImagesRepository _productImagesRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<ProductService> _logger;

        public ProductService(IProductRepository productRepository, IProductImagesRepository productImagesRepository, IMapper mapper, ILogger<ProductService> logger)
        {
            _productRepository = productRepository;
            _productImagesRepository = productImagesRepository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<QuitQEcommerce.Models.DTOs.Product.ProductDetailsDTO> AddProduct(AddProductDTO productDTO)
        {
            _logger.LogInformation("ProductService: Attempting to add new product: {ProductName}", productDTO.ProductName);
            var product = _mapper.Map<Product>(productDTO);
            var addedProduct = await _productRepository.Add(product);
            if (addedProduct == null)
            {
                _logger.LogError("ProductService: Failed to add product. Repository returned null.");
                throw new Exception("Failed to add product.");
            }
            var productWithDetails = await _productRepository.GetProductWithDetails(addedProduct.ProductId);
            _logger.LogInformation("ProductService: Successfully added product with ID: {ProductId}", addedProduct.ProductId);
            return _mapper.Map<QuitQEcommerce.Models.DTOs.Product.ProductDetailsDTO>(productWithDetails);
        }

        public async Task<bool> DeleteProduct(int productId)
        {
            _logger.LogInformation("ProductService: Attempting to delete product with ID: {ProductId}", productId);
            var product = await _productRepository.Delete(productId);
            if (product == null)
            {
                _logger.LogWarning("ProductService: Product with ID {ProductId} not found for deletion.", productId);
                throw new ProductNotFoundException($"Product with ID {productId} not found.");
            }
            _logger.LogInformation("ProductService: Successfully deleted product with ID: {ProductId}", productId);
            return true;
        }

        public async Task<QuitQEcommerce.Models.DTOs.Product.ProductDetailsDTO> GetProductDetails(int productId)
        {
            _logger.LogInformation("ProductService: Attempting to get details for product with ID: {ProductId}", productId);
            var product = await _productRepository.GetProductWithDetails(productId);
            if (product == null)
            {
                _logger.LogWarning("ProductService: Product with ID {ProductId} not found.", productId);
                throw new ProductNotFoundException($"Product with ID {productId} not found.");
            }
            _logger.LogInformation("ProductService: Successfully retrieved details for product with ID: {ProductId}", productId);
            return _mapper.Map<QuitQEcommerce.Models.DTOs.Product.ProductDetailsDTO>(product);
        }

        public async Task<PaginatedResponseDTO<ProductSearchResponseDTO>> SearchProducts(ProductSearchRequestDTO searchRequest)
        {
            _logger.LogInformation("ProductService: Searching products with criteria: {@SearchRequest}", searchRequest);
            var paginatedProducts = await _productRepository.SearchProductsPaginated(searchRequest);
            if (paginatedProducts.TotalCount == 0)
            {
                _logger.LogInformation("ProductService: No products found for search criteria: {@SearchRequest}", searchRequest);
                throw new NoEntriesInCollectionException("No products found matching the criteria.");
            }
            var mappedItems = _mapper.Map<IEnumerable<ProductSearchResponseDTO>>(paginatedProducts.Items);
            return new PaginatedResponseDTO<ProductSearchResponseDTO>(
                mappedItems,
                paginatedProducts.TotalCount,
                paginatedProducts.PageNumber,
                paginatedProducts.PageSize
            );
        }

        public async Task<QuitQEcommerce.Models.DTOs.Product.ProductDetailsDTO> UpdateProduct(UpdateProductDTO productDTO)
        {
            _logger.LogInformation("ProductService: Attempting to update product with ID: {ProductId}", productDTO.ProductId);
            var existingProduct = await _productRepository.Get(productDTO.ProductId);
            if (existingProduct == null)
            {
                _logger.LogWarning("ProductService: Product with ID {ProductId} not found for update.", productDTO.ProductId);
                throw new ProductNotFoundException($"Product with ID {productDTO.ProductId} not found.");
            }
            _mapper.Map(productDTO, existingProduct);
            var updatedProduct = await _productRepository.Update(existingProduct);
            if (updatedProduct == null)
            {
                _logger.LogError("ProductService: Failed to update product with ID: {ProductId}. Repository returned null.", productDTO.ProductId);
                throw new Exception("Failed to update product.");
            }
            var productWithDetails = await _productRepository.GetProductWithDetails(updatedProduct.ProductId);
            _logger.LogInformation("ProductService: Successfully updated product with ID: {ProductId}", updatedProduct.ProductId);
            return _mapper.Map<QuitQEcommerce.Models.DTOs.Product.ProductDetailsDTO>(productWithDetails);
        }

        public async Task<QuitQEcommerce.Models.DTOs.Product.ProductDetailsDTO> AddProductImage(AddProductImageDTO imageDTO)
        {
            _logger.LogInformation("ProductService: Attempting to add image for product ID: {ProductId}", imageDTO.ProductId);
            var product = await _productRepository.Get(imageDTO.ProductId);
            if (product == null)
            {
                _logger.LogWarning("ProductService: Product with ID {ProductId} not found when adding image.", imageDTO.ProductId);
                throw new ProductNotFoundException($"Product with ID {imageDTO.ProductId} not found.");
            }
            var productImage = _mapper.Map<ProductImages>(imageDTO);
            var addedImage = await _productImagesRepository.Add(productImage);
            if (addedImage == null)
            {
                // This check is crucial for catching repository failures
                _logger.LogError("ProductService: Failed to add product image for product ID: {ProductId}. Repository returned null.", imageDTO.ProductId);
                throw new Exception("Failed to add product image.");
            }
            var productWithDetails = await _productRepository.GetProductWithDetails(imageDTO.ProductId);
            _logger.LogInformation("ProductService: Successfully added image for product ID: {ProductId}", imageDTO.ProductId);
            return _mapper.Map<QuitQEcommerce.Models.DTOs.Product.ProductDetailsDTO>(productWithDetails);
        }

        public async Task<bool> RemoveProductImage(int imageSino)
        {
            _logger.LogInformation("ProductService: Attempting to remove product image with ID: {ImageSino}", imageSino);
            var image = await _productImagesRepository.Delete(imageSino);
            if (image == null)
            {
                _logger.LogWarning("ProductService: Product image with ID {ImageSino} not found for removal.", imageSino);
                throw new NoSuchEntityException($"Product image with ID {imageSino} not found.");
            }
            _logger.LogInformation("ProductService: Successfully removed product image with ID: {ImageSino}", imageSino);
            return true;
        }

        public async Task<ProductImages> GetProductImage(int imageSino)
        {
            var image = await _productImagesRepository.Get(imageSino);
            if (image == null)
            {
                throw new NoSuchEntityException($"Product image with ID {imageSino} not found.");
            }
            return image;
        }
    }
}