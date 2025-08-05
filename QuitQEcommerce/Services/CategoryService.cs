using AutoMapper;
using QuitQEcommerce.Exceptions;
using QuitQEcommerce.Interfaces;
using QuitQEcommerce.Models;
using QuitQEcommerce.Models.DTOs.Category;

namespace QuitQEcommerce.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IMapper _mapper;

        public CategoryService(ICategoryRepository categoryRepository, IMapper mapper)
        {
            _categoryRepository = categoryRepository;
            _mapper = mapper;
        }

        public async Task<CategoryDTO> AddCategory(AddCategoryDTO categoryDTO)
        {
            var category = _mapper.Map<CategoryMaster>(categoryDTO);
            var addedCategory = await _categoryRepository.Add(category);
            if (addedCategory == null)
            {
                throw new Exception("Failed to add category.");
            }
            var categoryWithDetails = await _categoryRepository.Get(addedCategory.CategoryId);
            return _mapper.Map<CategoryDTO>(categoryWithDetails);
        }

        public async Task<bool> DeleteCategory(int categoryId)
        {
            var category = await _categoryRepository.Delete(categoryId);
            if (category == null)
            {
                throw new NoSuchEntityException($"Category with ID {categoryId} not found.");
            }
            return true;
        }

        public async Task<ICollection<CategoryDTO>> GetAllCategories()
        {
            var categories = await _categoryRepository.GetAll();
            if (categories == null || !categories.Any())
            {
                throw new NoEntriesInCollectionException("No categories found.");
            }
            return _mapper.Map<ICollection<CategoryDTO>>(categories);
        }

        public async Task<CategoryDTO> GetCategoryById(int categoryId)
        {
            var category = await _categoryRepository.Get(categoryId);
            if (category == null)
            {
                throw new NoSuchEntityException($"Category with ID {categoryId} not found.");
            }
            return _mapper.Map<CategoryDTO>(category);
        }

        public async Task<CategoryDTO> UpdateCategory(CategoryDTO categoryDTO)
        {
            var existingCategory = await _categoryRepository.Get(categoryDTO.CategoryId);
            if (existingCategory == null)
            {
                throw new NoSuchEntityException($"Category with ID {categoryDTO.CategoryId} not found.");
            }
            _mapper.Map(categoryDTO, existingCategory);
            var updatedCategory = await _categoryRepository.Update(existingCategory);
            if (updatedCategory == null)
            {
                throw new Exception("Failed to update category.");
            }
            var categoryWithDetails = await _categoryRepository.Get(updatedCategory.CategoryId);
            return _mapper.Map<CategoryDTO>(categoryWithDetails);
        }
    }
}
