using QuitQEcommerce.Models.DTOs;
using QuitQEcommerce.Models.DTOs.Common;
using QuitQEcommerce.Models.DTOs.Product;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace QuitQEcommerce.Interfaces
{
    public interface IProductService
    {
        // Existing methods
        // AddProduct, UpdateProduct, GetProductDetails, AddProductImage, RemoveProductImage
        // Fully qualify ProductDetailsDTO in all relevant method signatures in the interface

        Task<QuitQEcommerce.Models.DTOs.Product.ProductDetailsDTO> AddProduct(AddProductDTO productDTO);
        Task<bool> DeleteProduct(int productId);
        Task<QuitQEcommerce.Models.DTOs.Product.ProductDetailsDTO> GetProductDetails(int productId);
        Task<QuitQEcommerce.Models.DTOs.Product.ProductDetailsDTO> UpdateProduct(UpdateProductDTO productDTO);
        Task<QuitQEcommerce.Models.DTOs.Product.ProductDetailsDTO> AddProductImage(AddProductImageDTO imageDTO); // Fully qualified here
        Task<bool> RemoveProductImage(int imageSino);

        // Updated method for paginated product search results
        Task<PaginatedResponseDTO<ProductSearchResponseDTO>> SearchProducts(ProductSearchRequestDTO searchRequest);
    }
}