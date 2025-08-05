using Moq;
using AutoMapper;
using QuitQEcommerce.Interfaces;
using QuitQEcommerce.Models; 
using QuitQEcommerce.Models.DTOs.User;  
using QuitQEcommerce.Services;  
using QuitQEcommerce.Exceptions;

namespace QuitQEcommerce.Tests
{
    public class UserServiceTests
    {
        private Mock<IUserRepository> _mockUserRepository;
        private Mock<IMapper> _mockMapper;
        private UserService _userService;

        [SetUp]
        public void Setup()
        {
            _mockUserRepository = new Mock<IUserRepository>();
            _mockMapper = new Mock<IMapper>();

            _userService = new UserService(
                _mockUserRepository.Object,
                _mockMapper.Object
            );
        }

        [Test]
        public async Task GetUserProfile_ReturnsUserProfileDTO_WhenUserExists()
        {
            // Arrange
            int userId = 1;
            var userFromRepo = new User { UserId = userId, UserName = "testuser", Email = "test@example.com" }; 
            var mappedUserDTO = new UserProfileDTO { UserId = userId, UserName = "testuser", Email = "test@example.com" };

            _mockUserRepository.Setup(repo => repo.Get(userId))
                .ReturnsAsync(userFromRepo);
            _mockMapper.Setup(mapper => mapper.Map<UserProfileDTO>(userFromRepo))
                .Returns(mappedUserDTO);

            // Act
            var result = await _userService.GetUserProfile(userId);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(userId, result.UserId);
            Assert.AreEqual("testuser", result.UserName);

            _mockUserRepository.Verify(repo => repo.Get(userId), Times.Once);
            _mockMapper.Verify(mapper => mapper.Map<UserProfileDTO>(userFromRepo), Times.Once);
        }

        [Test]
        public async Task GetUserProfile_ThrowsNoSuchEntityException_WhenUserDoesNotExist()
        {
            // Arrange
            int userId = 999;
            _mockUserRepository.Setup(repo => repo.Get(userId))
                .ReturnsAsync((Models.User)null);

            // Act & Assert
            Assert.ThrowsAsync<NoSuchEntityException>(async () => await _userService.GetUserProfile(userId));

            _mockUserRepository.Verify(repo => repo.Get(userId), Times.Once);
            _mockMapper.Verify(mapper => mapper.Map<UserProfileDTO>(It.IsAny<Models.User>()), Times.Never); 
        }

        [TearDown]
        public void Teardown()
        {
            _mockUserRepository = null;
            _mockMapper = null;
            _userService = null;
        }

    }
}