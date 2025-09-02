using QuitQEcommerce.Models;
using QuitQEcommerce.Models.DTOs;
using QuitQEcommerce.Models.DTOs.Common;
using QuitQEcommerce.Models.DTOs.Product;
using System.Threading.Tasks;

namespace QuitQEcommerce.Interfaces
{
    public interface IProductRepository : IRepositoryDB<Product, int>
    {
        Task<Product?> GetProductWithDetails(int productId);
        Task<bool> DecrementStock(int productId, int quantity);
        Task<bool> IncrementStock(int productId, int quantity);

        Task<PaginatedResponseDTO<Product>> SearchProductsPaginated(ProductSearchRequestDTO searchRequest);
    }
}