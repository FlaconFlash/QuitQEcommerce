using QuitQEcommerce.Models.DTOs.Category;

namespace QuitQEcommerce.Interfaces
{
    public interface ICategoryService
    {
        Task<CategoryDTO> AddCategory(AddCategoryDTO categoryDTO);
        Task<CategoryDTO> UpdateCategory(CategoryDTO categoryDTO);
        Task<bool> DeleteCategory(int categoryId);
        Task<CategoryDTO> GetCategoryById(int categoryId);
        Task<ICollection<CategoryDTO>> GetAllCategories();
    }
}
