// C:\Users\visha\OneDrive\Desktop\DotNet\Project\QuitQEcommerceSolution\QuitQEcommerce\Controllers\ProductController.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using QuitQEcommerce.Exceptions;
using QuitQEcommerce.Interfaces;
using QuitQEcommerce.Models;
using QuitQEcommerce.Models.DTOs;
using QuitQEcommerce.Models.DTOs.Common;
using QuitQEcommerce.Models.DTOs.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace QuitQEcommerce.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;
        private readonly ILogger<ProductController> _logger;

        public ProductController(IProductService productService, ILogger<ProductController> logger)
        {
            _productService = productService;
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

        [HttpPost]
        [Authorize(Roles = "Seller,Admin")]
        [ProducesResponseType(typeof(QuitQEcommerce.Models.DTOs.Product.ProductDetailsDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddProduct([FromBody] QuitQEcommerce.Models.DTOs.Product.AddProductDTO productDTO)
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("ProductController: Invalid model state for adding product: {@ModelStateErrors}", ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)));
                return BadRequest(new ErrorModel(400, "Validation failed: " + string.Join("; ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage))));
            }
            try
            {
                _logger.LogInformation("ProductController: Received request to add product: {ProductName}", productDTO.ProductName);
                if (User.IsInRole("Seller"))
                {
                    var tokenSellerId = GetUserIdFromToken();
                    productDTO.SellerId = tokenSellerId;
                }
                var newProduct = await _productService.AddProduct(productDTO);
                _logger.LogInformation("ProductController: Product added successfully with ID: {ProductId}", newProduct.ProductId);
                return Ok(newProduct);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "ProductController: An unexpected error occurred while adding a product.");
                return StatusCode(StatusCodes.Status500InternalServerError, new ErrorModel(500, "An unexpected error occurred. Please try again later."));
            }
        }

        [HttpPut]
        [Authorize(Roles = "Seller,Admin")]
        [ProducesResponseType(typeof(QuitQEcommerce.Models.DTOs.Product.ProductDetailsDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateProduct([FromBody] QuitQEcommerce.Models.DTOs.Product.UpdateProductDTO productDTO)
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("ProductController: Invalid model state for updating product: {@ModelStateErrors}", ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)));
                return BadRequest(new ErrorModel(400, "Validation failed: " + string.Join("; ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage))));
            }
            try
            {
                _logger.LogInformation("ProductController: Received request to update product with ID: {ProductId}", productDTO.ProductId);
                var existingProduct = await _productService.GetProductDetails(productDTO.ProductId);
                if (User.IsInRole("Seller"))
                {
                    var tokenSellerId = GetUserIdFromToken();
                    if (existingProduct.SellerId != tokenSellerId)
                    {
                        _logger.LogWarning("ProductController: Seller {TokenSellerId} attempted to update product {ProductId} owned by another seller {ProductOwnerId}. Forbidden.", tokenSellerId, productDTO.ProductId, existingProduct.SellerId);
                        return StatusCode(StatusCodes.Status403Forbidden, new ErrorModel(403, "You are not authorized to update this product."));
                    }
                }
                var updatedProduct = await _productService.UpdateProduct(productDTO);
                _logger.LogInformation("ProductController: Product updated successfully for ID: {ProductId}", updatedProduct.ProductId);
                return Ok(updatedProduct);
            }
            catch (ProductNotFoundException pnfe)
            {
                _logger.LogWarning(pnfe, "ProductController: Product with ID {ProductId} not found for update.", productDTO.ProductId);
                return NotFound(new ErrorModel(404, pnfe.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "ProductController: An unexpected error occurred while updating product with ID {ProductId}.", productDTO.ProductId);
                return StatusCode(StatusCodes.Status500InternalServerError, new ErrorModel(500, "An unexpected error occurred. Please try again later."));
            }
        }

        [HttpDelete("{productId}")]
        [Authorize(Roles = "Seller,Admin")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteProduct(int productId)
        {
            try
            {
                _logger.LogInformation("ProductController: Received request to delete product with ID: {ProductId}", productId);
                var existingProduct = await _productService.GetProductDetails(productId);
                if (User.IsInRole("Seller"))
                {
                    var tokenSellerId = GetUserIdFromToken();
                    if (existingProduct.SellerId != tokenSellerId)
                    {
                        _logger.LogWarning("ProductController: Seller {TokenSellerId} attempted to delete product {ProductId} owned by another seller {ProductOwnerId}. Forbidden.", tokenSellerId, productId, existingProduct.SellerId);
                        return StatusCode(StatusCodes.Status403Forbidden, new ErrorModel(403, "You are not authorized to delete this product."));
                    }
                }
                var result = await _productService.DeleteProduct(productId);
                if (!result)
                {
                    _logger.LogWarning("ProductController: Product with ID {ProductId} was not deleted, possibly due to underlying issues.", productId);
                    return StatusCode(StatusCodes.Status500InternalServerError, new ErrorModel(500, "Failed to delete product."));
                }
                _logger.LogInformation("ProductController: Product deleted successfully with ID: {ProductId}", productId);
                return Ok(result);
            }
            catch (ProductNotFoundException pnfe)
            {
                _logger.LogWarning(pnfe, "ProductController: Product with ID {ProductId} not found for deletion.", productId);
                return NotFound(new ErrorModel(404, pnfe.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "ProductController: An unexpected error occurred while deleting product with ID {ProductId}.", productId);
                return StatusCode(StatusCodes.Status500InternalServerError, new ErrorModel(500, "An unexpected error occurred. Please try again later."));
            }
        }

        [HttpGet("{productId}")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(QuitQEcommerce.Models.DTOs.Product.ProductDetailsDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetProductDetails(int productId)
        {
            try
            {
                _logger.LogInformation("ProductController: Received request for product details for ID: {ProductId}", productId);
                var productDetails = await _productService.GetProductDetails(productId);
                return Ok(productDetails);
            }
            catch (ProductNotFoundException pnfe)
            {
                _logger.LogWarning(pnfe, "ProductController: Product details for ID {ProductId} not found.", productId);
                return NotFound(new ErrorModel(404, pnfe.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "ProductController: An unexpected error occurred while getting product details for ID {ProductId}.", productId);
                return StatusCode(StatusCodes.Status500InternalServerError, new ErrorModel(500, "An unexpected error occurred. Please try again later."));
            }
        }

        [HttpPost("search")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(PaginatedResponseDTO<ProductSearchResponseDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> SearchProducts([FromBody] QuitQEcommerce.Models.DTOs.Product.ProductSearchRequestDTO searchRequest)
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("ProductController: Invalid model state for product search: {@ModelStateErrors}", ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)));
                return BadRequest(new ErrorModel(400, "Validation failed: " + string.Join("; ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage))));
            }
            try
            {
                _logger.LogInformation("ProductController: Received product search request: {@SearchRequest}", searchRequest);
                var paginatedProducts = await _productService.SearchProducts(searchRequest);
                return Ok(paginatedProducts);
            }
            catch (NoEntriesInCollectionException neice)
            {
                _logger.LogInformation(neice, "ProductController: No products found for search criteria: {@SearchRequest}", searchRequest);
                return NotFound(new ErrorModel(404, neice.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "ProductController: An unexpected error occurred while searching products with criteria: {@SearchRequest}", searchRequest);
                return StatusCode(StatusCodes.Status500InternalServerError, new ErrorModel(500, "An unexpected error occurred. Please try again later."));
            }
        }

        [HttpPost("images")]
        [Authorize(Roles = "Seller,Admin")]
        [ProducesResponseType(typeof(QuitQEcommerce.Models.DTOs.Product.ProductDetailsDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddProductImage([FromBody] QuitQEcommerce.Models.DTOs.Product.AddProductImageDTO imageDTO)
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("ProductController: Invalid model state for adding product image: {@ModelStateErrors}", ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)));
                return BadRequest(new ErrorModel(400, "Validation failed: " + string.Join("; ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage))));
            }
            try
            {
                _logger.LogInformation("ProductController: Received request to add image for product ID: {ProductId}", imageDTO.ProductId);
                var existingProduct = await _productService.GetProductDetails(imageDTO.ProductId);
                if (User.IsInRole("Seller"))
                {
                    var tokenSellerId = GetUserIdFromToken();
                    if (existingProduct.SellerId != tokenSellerId)
                    {
                        _logger.LogWarning("ProductController: Seller {TokenSellerId} attempted to add image to product {ProductId} owned by another seller {ProductOwnerId}. Forbidden.", tokenSellerId, imageDTO.ProductId, existingProduct.SellerId);
                        return StatusCode(StatusCodes.Status403Forbidden, new ErrorModel(403, "You are not authorized to add images to this product."));
                    }
                }
                var updatedProductDetails = await _productService.AddProductImage(imageDTO);
                _logger.LogInformation("ProductController: Product image added successfully for product ID: {ProductId}", updatedProductDetails.ProductId);
                return Ok(updatedProductDetails);
            }
            catch (ProductNotFoundException pnfe)
            {
                _logger.LogWarning(pnfe, "ProductController: Product with ID {ProductId} not found for adding image.", imageDTO.ProductId);
                return NotFound(new ErrorModel(404, pnfe.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "ProductController: An unexpected error occurred while adding product image for product ID {ProductId}.", imageDTO.ProductId);
                return StatusCode(StatusCodes.Status500InternalServerError, new ErrorModel(500, "An unexpected error occurred. Please try again later."));
            }
        }

        [HttpDelete("images/{imageSino}")]
        [Authorize(Roles = "Seller,Admin")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> RemoveProductImage(int imageSino)
        {
            try
            {
                // Retrieve the image to get its associated product ID
                var imageToDelete = await _productService.GetProductImage(imageSino);
                if (imageToDelete == null)
                {
                    _logger.LogWarning("ProductController: Product image with ID {ImageSino} not found for deletion.", imageSino);
                    return NotFound(new ErrorModel(404, "Product image not found."));
                }

                var existingProduct = await _productService.GetProductDetails(imageToDelete.ProductId);
                if (User.IsInRole("Seller"))
                {
                    var tokenSellerId = GetUserIdFromToken();
                    if (existingProduct.SellerId != tokenSellerId)
                    {
                        _logger.LogWarning("ProductController: Seller {TokenSellerId} attempted to delete product image {ImageSino} from another seller's product. Forbidden.", tokenSellerId, imageSino);
                        return StatusCode(StatusCodes.Status403Forbidden, new ErrorModel(403, "You are not authorized to delete this product image."));
                    }
                }

                var result = await _productService.RemoveProductImage(imageSino);
                if (!result)
                {
                    _logger.LogWarning("ProductController: Product image with ID {ImageSino} was not deleted, possibly due to underlying issues.", imageSino);
                    return StatusCode(StatusCodes.Status500InternalServerError, new ErrorModel(500, "Failed to delete product image."));
                }

                _logger.LogInformation("ProductController: Product image deleted successfully with ID: {ImageSino}", imageSino);
                return Ok(result);
            }
            catch (NoSuchEntityException nsee)
            {
                _logger.LogWarning(nsee, "ProductController: Product image with ID {ImageSino} not found for deletion.", imageSino);
                return NotFound(new ErrorModel(404, nsee.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "ProductController: An unexpected error occurred while deleting product image with ID {ImageSino}.", imageSino);
                return StatusCode(StatusCodes.Status500InternalServerError, new ErrorModel(500, "An unexpected error occurred. Please try again later."));
            }
        }
    }
}