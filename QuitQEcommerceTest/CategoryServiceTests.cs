using Moq;
using AutoMapper;
using QuitQEcommerce.Interfaces;
using QuitQEcommerce.Models;
using QuitQEcommerce.Models.DTOs.Category; 
using QuitQEcommerce.Services; 
using QuitQEcommerce.Exceptions;

namespace QuitQEcommerce.Tests
{
    public class CategoryServiceTests
    {
        private Mock<ICategoryRepository> _mockCategoryRepository;
        private Mock<IMapper> _mockMapper;
        private CategoryService _categoryService;

        [SetUp]
        public void Setup()
        {
            _mockCategoryRepository = new Mock<ICategoryRepository>();
            _mockMapper = new Mock<IMapper>();
            _categoryService = new CategoryService(
                _mockCategoryRepository.Object,
                _mockMapper.Object
            );
        }

        [Test]
        public async Task AddCategory_ReturnsCategoryDTO_OnSuccess()
        {
            // Arrange
            var addCategoryDTO = new AddCategoryDTO { CategoryName = "Electronics", Status = 1 };
            var categoryEntity = new CategoryMaster
            {
                CategoryId = 1,
                CategoryName = "Electronics",
                Status = 1,
            };
            var categoryDTO = new CategoryDTO { CategoryId = 1, CategoryName = "Electronics", StatusName = "Active" };

            _mockMapper.Setup(m => m.Map<CategoryMaster>(It.IsAny<AddCategoryDTO>()))
                       .Returns(categoryEntity);

            _mockCategoryRepository.Setup(repo => repo.Add(It.IsAny<CategoryMaster>()))
                                   .ReturnsAsync(categoryEntity);


            _mockCategoryRepository.Setup(repo => repo.Get(categoryEntity.CategoryId)) 
                                   .ReturnsAsync(categoryEntity);

            _mockMapper.Setup(m => m.Map<CategoryDTO>(It.IsAny<CategoryMaster>()))
                       .Returns(categoryDTO);

            // Act
            var result = await _categoryService.AddCategory(addCategoryDTO);

            // Assert
            Assert.IsNotNull(result); 
            Assert.AreEqual(categoryDTO.CategoryId, result.CategoryId);
            Assert.AreEqual(categoryDTO.CategoryName, result.CategoryName);
            Assert.AreEqual(categoryDTO.StatusName, result.StatusName);

            _mockMapper.Verify(m => m.Map<CategoryMaster>(It.IsAny<AddCategoryDTO>()), Times.Once);
            _mockCategoryRepository.Verify(repo => repo.Add(It.IsAny<CategoryMaster>()), Times.Once);
            _mockCategoryRepository.Verify(repo => repo.Get(categoryEntity.CategoryId), Times.Once);
            _mockMapper.Verify(m => m.Map<CategoryDTO>(It.IsAny<CategoryMaster>()), Times.Once);
        }

        [Test]
        public async Task GetAllCategories_ReturnsCollectionOfCategoryDTOs_WhenCategoriesExist()
        {
            // Arrange
            var categoriesFromRepo = new List<CategoryMaster>
            {
                new CategoryMaster { CategoryId = 1, CategoryName = "Electronics", Status = 1 },
                new CategoryMaster { CategoryId = 2, CategoryName = "Apparel", Status = 1 }
            };
            var mappedCategoryDTOs = new List<CategoryDTO>
            {
                new CategoryDTO { CategoryId = 1, CategoryName = "Electronics", StatusName = "Active" },
                new CategoryDTO { CategoryId = 2, CategoryName = "Apparel", StatusName = "Active" }
            };

            _mockCategoryRepository.Setup(repo => repo.GetAll())
                                   .ReturnsAsync(categoriesFromRepo);
            _mockMapper.Setup(m => m.Map<ICollection<CategoryDTO>>(categoriesFromRepo))
                       .Returns(mappedCategoryDTOs);

            // Act
            var result = await _categoryService.GetAllCategories();

            // Assert
            Assert.IsNotNull(result);
            Assert.That(result.Count, Is.EqualTo(2));
            Assert.That(result, Has.Some.Property("CategoryName").EqualTo("Electronics"));

            _mockCategoryRepository.Verify(repo => repo.GetAll(), Times.Once);
            _mockMapper.Verify(m => m.Map<ICollection<CategoryDTO>>(categoriesFromRepo), Times.Once);
        }

        [Test]
        public async Task GetAllCategories_ThrowsNoEntriesInCollectionException_WhenNoCategoriesFound()
        {
            // Arrange
            _mockCategoryRepository.Setup(repo => repo.GetAll())
                                   .ReturnsAsync(new List<CategoryMaster>()); // No categories

            // Act & Assert
            Assert.ThrowsAsync<NoEntriesInCollectionException>(async () => await _categoryService.GetAllCategories());

            _mockCategoryRepository.Verify(repo => repo.GetAll(), Times.Once);
            _mockMapper.Verify(m => m.Map<ICollection<CategoryDTO>>(It.IsAny<List<CategoryMaster>>()), Times.Never);
        }

        [TearDown]
        public void Teardown()
        {
            _mockCategoryRepository = null;
            _mockMapper = null;
            _categoryService = null;
        }
    }
}