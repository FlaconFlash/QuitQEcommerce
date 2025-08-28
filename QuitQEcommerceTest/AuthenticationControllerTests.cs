using NUnit.Framework;
using Moq;
using QuitQEcommerce.Controllers;
using QuitQEcommerce.Services;
using QuitQEcommerce.Models.DTOs.Auth;
using QuitQEcommerce.Models.DTOs.Authentication;
using QuitQEcommerce.Exceptions;
using QuitQEcommerce.Interfaces;
using log4net;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;
using System.Text;

namespace QuitQEcommerce.Tests
{
    public class AuthenticationControllerTests
    {
        private Mock<IAuthService> _mockAuthService;
        private AuthenticationController _controller;
        private ILog _logger;

        [SetUp]
        public void Setup()
        {
            _mockAuthService = new Mock<IAuthService>();
            _logger = LogManager.GetLogger(typeof(AuthenticationControllerTests));
            _controller = new AuthenticationController(_mockAuthService.Object);
        }

        [Test]
        public async Task Login_ReturnsOkResult_WhenValidCredentials()
        {
            // Arrange
            var loginDTO = new LoginRequestDTO
            {
                Username = "testuser",
                Password = "testpass"
            };

            var expectedResponse = new LoginResponseDTO
            {
                Username = "testuser",
                Token = "test-token",
                Role = "Buyer",
                RefId = 1
            };

            _mockAuthService.Setup(service => service.Login(loginDTO))
                           .ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Login(loginDTO);

            // Assert
            Assert.IsInstanceOf<OkObjectResult>(result);
            var okResult = result as OkObjectResult;
            Assert.AreEqual(200, okResult.StatusCode);
            
            var response = okResult.Value as LoginResponseDTO;
            Assert.IsNotNull(response);
            Assert.AreEqual(expectedResponse.Username, response.Username);
            Assert.AreEqual(expectedResponse.Token, response.Token);
            Assert.AreEqual(expectedResponse.Role, response.Role);
        }

        [Test]
        public async Task Login_ReturnsBadRequest_WhenInvalidCredentials()
        {
            // Arrange
            var loginDTO = new LoginRequestDTO
            {
                Username = "invaliduser",
                Password = "wrongpass"
            };

            _mockAuthService.Setup(service => service.Login(loginDTO))
                           .ThrowsAsync(new Exceptions.UnauthorizedAccessException("Invalid username or password."));

            // Act
            var result = await _controller.Login(loginDTO);

            // Assert
            Assert.IsInstanceOf<UnauthorizedObjectResult>(result);
            var unauthorizedResult = result as UnauthorizedObjectResult;
            Assert.AreEqual(401, unauthorizedResult.StatusCode);
        }

        [Test]
        public async Task RegisterUser_ReturnsCreatedResult_WhenValidRegistration()
        {
            // Arrange
            var registerDTO = new RegisterUserRequestDTO
            {
                Username = "newuser",
                Email = "newuser@example.com",
                Password = "testpass",
                AddressId = 1
            };

            var expectedResponse = new LoginResponseDTO
            {
                Username = "newuser",
                Token = "test-token",
                Role = "Buyer",
                RefId = 1
            };

            _mockAuthService.Setup(service => service.Register(registerDTO, "Buyer"))
                           .ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.RegisterUser(registerDTO);

            // Assert
            Assert.IsInstanceOf<CreatedResult>(result);
            var createdResult = result as CreatedResult;
            Assert.AreEqual(201, createdResult.StatusCode);
            
            var response = createdResult.Value as LoginResponseDTO;
            Assert.IsNotNull(response);
            Assert.AreEqual(expectedResponse.Username, response.Username);
            Assert.AreEqual(expectedResponse.Token, response.Token);
        }

        [Test]
        public async Task RegisterUser_ReturnsBadRequest_WhenUserAlreadyExists()
        {
            // Arrange
            var registerDTO = new RegisterUserRequestDTO
            {
                Username = "existinguser",
                Email = "existinguser@example.com",
                Password = "testpass"
            };

            _mockAuthService.Setup(service => service.Register(registerDTO, "Buyer"))
                           .ThrowsAsync(new UserAlreadyExistsException("User with username 'existinguser' already exists."));

            // Act
            var result = await _controller.RegisterUser(registerDTO);

            // Assert
            Assert.IsInstanceOf<ConflictObjectResult>(result);
            var conflictResult = result as ConflictObjectResult;
            Assert.AreEqual(409, conflictResult.StatusCode);
        }

        [Test]
        public async Task RegisterSeller_ReturnsCreatedResult_WhenValidRegistration()
        {
            // Arrange
            var registerDTO = new RegisterSellerRequestDTO
            {
                Username = "newseller",
                Email = "newseller@example.com",
                Password = "testpass",
                SellerName = "Test Company", // Fixed property name
                AddressId = 1
            };

            var expectedResponse = new LoginResponseDTO
            {
                Username = "newseller",
                Token = "test-token",
                Role = "Seller",
                RefId = 1
            };

            _mockAuthService.Setup(service => service.Register(registerDTO, "Seller"))
                           .ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.RegisterSeller(registerDTO);

            // Assert
            Assert.IsInstanceOf<CreatedResult>(result);
            var createdResult = result as CreatedResult;
            Assert.AreEqual(201, createdResult.StatusCode);
            
            var response = createdResult.Value as LoginResponseDTO;
            Assert.IsNotNull(response);
            Assert.AreEqual(expectedResponse.Username, response.Username);
            Assert.AreEqual(expectedResponse.Role, response.Role);
        }

        [Test]
        public async Task RegisterAdmin_ReturnsCreatedResult_WhenValidRegistration()
        {
            // Arrange
            var registerDTO = new RegisterAdminDTO
            {
                Username = "newadmin",
                Email = "newadmin@example.com",
                Password = "testpass"
            };

            var expectedResponse = new LoginResponseDTO
            {
                Username = "newadmin",
                Token = "test-token",
                Role = "Admin",
                RefId = 1
            };

            _mockAuthService.Setup(service => service.Register(registerDTO, "Admin"))
                           .ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.RegisterAdmin(registerDTO);

            // Assert
            Assert.IsInstanceOf<CreatedResult>(result);
            var createdResult = result as CreatedResult;
            Assert.AreEqual(201, createdResult.StatusCode);
            
            var response = createdResult.Value as LoginResponseDTO;
            Assert.IsNotNull(response);
            Assert.AreEqual(expectedResponse.Username, response.Username);
            Assert.AreEqual(expectedResponse.Role, response.Role);
        }

        [Test]
        public async Task RegisterUser_ReturnsBadRequest_WhenAddressNotFound()
        {
            // Arrange
            var registerDTO = new RegisterUserRequestDTO
            {
                Username = "newuser",
                Email = "newuser@example.com",
                Password = "testpass",
                AddressId = 999 // Non-existent address
            };

            _mockAuthService.Setup(service => service.Register(registerDTO, "Buyer"))
                           .ThrowsAsync(new NoSuchEntityException("Address with ID 999 not found."));

            // Act
            var result = await _controller.RegisterUser(registerDTO);

            // Assert
            Assert.IsInstanceOf<BadRequestObjectResult>(result);
            var badRequestResult = result as BadRequestObjectResult;
            Assert.AreEqual(400, badRequestResult.StatusCode);
        }

        [TearDown]
        public void Teardown()
        {
            _mockAuthService = null;
            _controller = null;
        }
    }
} 