using Microsoft.EntityFrameworkCore;
using QuitQEcommerce.Contexts;
using QuitQEcommerce.Exceptions;
using QuitQEcommerce.Interfaces;
using QuitQEcommerce.Models;
using QuitQEcommerce.Models.DTOs;
using QuitQEcommerce.Models.DTOs.Common; 
using QuitQEcommerce.Models.DTOs.Product;
using System.Linq; 
using System.Threading.Tasks; 

namespace QuitQEcommerce.Repositories
{
    public class ProductRepository : RepositoryDB<Product, int>, IProductRepository
    {
        private readonly QuitQEcomContext _context;

        public ProductRepository(QuitQEcomContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Product?> GetProductWithDetails(int productId)
        {
            return await _context.Products
                .Include(p => p.CategoryMaster)
                .Include(p => p.Seller)
                .Include(p => p.ProductStatusMaster)
                .Include(p => p.ProductImages)
                .FirstOrDefaultAsync(p => p.ProductId == productId);
        }

        public async Task<PaginatedResponseDTO<Product>> SearchProductsPaginated(ProductSearchRequestDTO searchRequest)
        {
            IQueryable<Product> query = _context.Products
                                                .Include(p => p.CategoryMaster)
                                                .Include(p => p.Seller)
                                                .Include(p => p.ProductStatusMaster)
                                                .Include(p => p.ProductImages); 

            if (!string.IsNullOrWhiteSpace(searchRequest.SearchTerm)) 
            {
                query = query.Where(p => p.ProductName.Contains(searchRequest.SearchTerm) ||
                                         p.Description.Contains(searchRequest.SearchTerm));
            }
            if (searchRequest.CategoryId.HasValue)
            {
                query = query.Where(p => p.CategoryId == searchRequest.CategoryId.Value);
            }
            if (searchRequest.MinPrice.HasValue)
            {
                query = query.Where(p => p.Price >= searchRequest.MinPrice.Value);
            }
            if (searchRequest.MaxPrice.HasValue)
            {
                query = query.Where(p => p.Price <= searchRequest.MaxPrice.Value);
            }
            if (searchRequest.SellerId.HasValue)
            {
                query = query.Where(p => p.SellerId == searchRequest.SellerId.Value);
            }
            if (searchRequest.ProductStatus.HasValue) 
            {
                query = query.Where(p => p.ProductStatus == searchRequest.ProductStatus.Value);
            }
            else
            {
               
                query = query.Where(p => p.ProductStatus == 1); 
            }

            int totalCount = await query.CountAsync();

            var products = await query
                .OrderBy(p => p.ProductId) 
                .Skip((searchRequest.PageNumber - 1) * searchRequest.PageSize)
                .Take(searchRequest.PageSize)
                .ToListAsync();

            return new PaginatedResponseDTO<Product>(products, totalCount, searchRequest.PageNumber, searchRequest.PageSize);
        }

        public async Task<bool> DecrementStock(int productId, int quantity)
        {
            var product = await _context.Products.FirstOrDefaultAsync(p => p.ProductId == productId);
            if (product == null)
            {
                throw new ProductNotFoundException($"Product with ID {productId} not found.");
            }
            if (product.Stock < quantity)
            {
                throw new OutOfStockException($"Not enough stock for product ID {productId}. Available: {product.Stock}, Requested: {quantity}");
            }

            product.Stock -= quantity;
            await _context.SaveChangesAsync();
            _context.ChangeTracker.Clear();
            return true;
        }

        public async Task<bool> IncrementStock(int productId, int quantity)
        {
            var product = await _context.Products.FirstOrDefaultAsync(p => p.ProductId == productId);
            if (product == null)
            {
                throw new ProductNotFoundException($"Product with ID {productId} not found.");
            }

            product.Stock += quantity;
            await _context.SaveChangesAsync();
            _context.ChangeTracker.Clear();
            return true;
        }
    }
}