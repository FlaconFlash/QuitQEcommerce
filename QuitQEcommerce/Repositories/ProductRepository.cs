using Microsoft.EntityFrameworkCore;
using QuitQEcommerce.Contexts;
using QuitQEcommerce.Exceptions;
using QuitQEcommerce.Interfaces;
using QuitQEcommerce.Models;
using QuitQEcommerce.Models.DTOs;
using QuitQEcommerce.Models.DTOs.Common; // Add this using directive for PaginatedResponseDTO
using QuitQEcommerce.Models.DTOs.Product;
using System.Linq; // Ensure this is present
using System.Threading.Tasks; // Ensure this is present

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

        /// <summary>
        /// Searches products with optional filters and returns paginated results including total count.
        /// </summary>
        /// <param name="searchRequest">DTO containing search criteria and pagination parameters.</param>
        /// <returns>A PaginatedResponseDTO of Product entities.</returns>
        public async Task<PaginatedResponseDTO<Product>> SearchProductsPaginated(ProductSearchRequestDTO searchRequest)
        {
            IQueryable<Product> query = _context.Products
                                                .Include(p => p.CategoryMaster)
                                                .Include(p => p.Seller)
                                                .Include(p => p.ProductStatusMaster)
                                                .Include(p => p.ProductImages); // Include ProductImages for full details

            if (!string.IsNullOrWhiteSpace(searchRequest.SearchTerm)) // Changed from ProductName to SearchTerm to be generic
            {
                query = query.Where(p => p.ProductName.Contains(searchRequest.SearchTerm) ||
                                         p.Description.Contains(searchRequest.SearchTerm)); // Assuming products have a Description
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
            if (searchRequest.ProductStatus.HasValue) // Assuming ProductStatus is part of ProductSearchRequestDTO
            {
                query = query.Where(p => p.ProductStatus == searchRequest.ProductStatus.Value);
            }
            else
            {
                // Default to active/available products if status not specified
                query = query.Where(p => p.ProductStatus == 1); // Assuming 1 is 'Available' based on your context setup
            }

            // Get total count BEFORE applying Skip/Take for pagination
            int totalCount = await query.CountAsync();

            // Apply pagination
            var products = await query
                .OrderBy(p => p.ProductId) // Ensure consistent ordering for pagination
                                           // You might want to allow dynamic sorting via DTO
                .Skip((searchRequest.PageNumber - 1) * searchRequest.PageSize)
                .Take(searchRequest.PageSize)
                .ToListAsync();

            // Return the paginated response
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