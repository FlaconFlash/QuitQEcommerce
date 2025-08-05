using System.ComponentModel.DataAnnotations;

namespace QuitQEcommerce.Models.DTOs.Product
{
    public class ProductSearchRequestDTO
    {
        public string? SearchTerm { get; set; }
        public int? CategoryId { get; set; }
        public double? MinPrice { get; set; }
        public double? MaxPrice { get; set; }
        public int? SellerId { get; set; }
        public int? ProductStatus { get; set; } // Assuming you have this for searching by status based on ProductRepository
        // ... include any other existing search properties you have here

        // --- PAGINATION PROPERTIES (Ensure these are defined ONLY ONCE) ---
        [Range(1, int.MaxValue, ErrorMessage = "Page number must be at least 1.")]
        public int PageNumber { get; set; } = 1; // Default to first page

        [Range(1, 100, ErrorMessage = "Page size must be between 1 and 100.")] // Adjust max range if needed
        public int PageSize { get; set; } = 10; // Default to 10 items per page
    }
}