using QuitQEcommerce.Models.DTOs;
using QuitQEcommerce.Models.DTOs.Common;
using QuitQEcommerce.Models.DTOs.Product;
using System.Collections.Generic;
using System.Threading.Tasks;
using QuitQEcommerce.Models; // Make sure to include this for the ProductImages model

namespace QuitQEcommerce.Interfaces
{
    public interface IProductService
    {
        Task<QuitQEcommerce.Models.DTOs.Product.ProductDetailsDTO> AddProduct(AddProductDTO productDTO);
        Task<bool> DeleteProduct(int productId);
        Task<QuitQEcommerce.Models.DTOs.Product.ProductDetailsDTO> GetProductDetails(int productId);
        Task<QuitQEcommerce.Models.DTOs.Product.ProductDetailsDTO> UpdateProduct(UpdateProductDTO productDTO);
        Task<QuitQEcommerce.Models.DTOs.Product.ProductDetailsDTO> AddProductImage(AddProductImageDTO imageDTO);
        Task<bool> RemoveProductImage(int imageSino);
        Task<PaginatedResponseDTO<ProductSearchResponseDTO>> SearchProducts(ProductSearchRequestDTO searchRequest);

        // NEW: Add a method to get a single product image by its ID
        Task<ProductImages> GetProductImage(int imageSino);
    }
}