using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QuitQEcommerce.Exceptions;
using QuitQEcommerce.Interfaces;
using QuitQEcommerce.Models;
using QuitQEcommerce.Models.DTOs.Category;

namespace QuitQEcommerce.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _categoryService;
        private readonly ILogger<CategoryController> _logger;

        public CategoryController(ICategoryService categoryService, ILogger<CategoryController> logger)
        {
            _categoryService = categoryService;
            _logger = logger;
        }

        [HttpGet]
        [AllowAnonymous] // Anyone can view categories
        [ProducesResponseType(typeof(ICollection<CategoryDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAllCategories()
        {
            try
            {
                var categories = await _categoryService.GetAllCategories();
                return Ok(categories);
            }
            catch (NoEntriesInCollectionException neice)
            {
                _logger.LogInformation(neice, "No categories found.");
                return NotFound(new ErrorModel(404, neice.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred while getting all categories.");
                return StatusCode(StatusCodes.Status500InternalServerError, new ErrorModel(500, "An unexpected error occurred. Please try again later."));
            }
        }

        [HttpGet("{categoryId}")]
        [AllowAnonymous] // Anyone can view category by ID
        [ProducesResponseType(typeof(CategoryDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetCategoryById(int categoryId)
        {
            try
            {
                var category = await _categoryService.GetCategoryById(categoryId);
                return Ok(category);
            }
            catch (NoSuchEntityException nsee)
            {
                _logger.LogWarning(nsee, "Category with ID {CategoryId} not found.", categoryId);
                return NotFound(new ErrorModel(404, nsee.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred while getting category by ID {CategoryId}.", categoryId);
                return StatusCode(StatusCodes.Status500InternalServerError, new ErrorModel(500, "An unexpected error occurred. Please try again later."));
            }
        }

        [HttpPost]
        [Authorize(Roles = "Admin")] // Only admins can add categories
        [ProducesResponseType(typeof(CategoryDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddCategory([FromBody] AddCategoryDTO categoryDTO)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var newCategory = await _categoryService.AddCategory(categoryDTO);
                return Ok(newCategory);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred while adding a category.");
                return StatusCode(StatusCodes.Status500InternalServerError, new ErrorModel(500, "An unexpected error occurred. Please try again later."));
            }
        }

        [HttpPut]
        [Authorize(Roles = "Admin")] // Only admins can update categories
        [ProducesResponseType(typeof(CategoryDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateCategory([FromBody] CategoryDTO categoryDTO)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var updatedCategory = await _categoryService.UpdateCategory(categoryDTO);
                return Ok(updatedCategory);
            }
            catch (NoSuchEntityException nsee)
            {
                _logger.LogWarning(nsee, "Category with ID {CategoryId} not found for update.", categoryDTO.CategoryId);
                return NotFound(new ErrorModel(404, nsee.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred while updating category with ID {CategoryId}.", categoryDTO.CategoryId);
                return StatusCode(StatusCodes.Status500InternalServerError, new ErrorModel(500, "An unexpected error occurred. Please try again later."));
            }
        }

        [HttpDelete("{categoryId}")]
        [Authorize(Roles = "Admin")] // Only admins can delete categories
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteCategory(int categoryId)
        {
            try
            {
                var result = await _categoryService.DeleteCategory(categoryId);
                if (!result)
                {
                    _logger.LogWarning("Category with ID {CategoryId} was not deleted, possibly due to underlying issues.", categoryId);
                    return StatusCode(StatusCodes.Status500InternalServerError, new ErrorModel(500, "Failed to delete category."));
                }
                return Ok(result);
            }
            catch (NoSuchEntityException nsee)
            {
                _logger.LogWarning(nsee, "Category with ID {CategoryId} not found for deletion.", categoryId);
                return NotFound(new ErrorModel(404, nsee.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred while deleting category with ID {CategoryId}.", categoryId);
                return StatusCode(StatusCodes.Status500InternalServerError, new ErrorModel(500, "An unexpected error occurred. Please try again later."));
            }
        }
    }
}
