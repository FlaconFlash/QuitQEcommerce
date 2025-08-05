using System.ComponentModel.DataAnnotations;

namespace QuitQEcommerce.Models.DTOs.Category
{
    public class AddCategoryDTO
    {
        [Required]
        public string CategoryName { get; set; } = string.Empty;
        public int Status { get; set; } = 1; // Default to 'Active'
    }
}
