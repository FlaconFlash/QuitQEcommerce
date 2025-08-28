using NUnit.Framework;
using Moq;
using AutoMapper;
using QuitQEcommerce.Interfaces;
using QuitQEcommerce.Models;
using QuitQEcommerce.Models.DTOs.Auth;
using QuitQEcommerce.Models.DTOs.Authentication;
using QuitQEcommerce.Services;
using QuitQEcommerce.Exceptions;
using log4net;
using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using QuitQEcommerce.Contexts;

namespace QuitQEcommerce.Tests
{
    public class AuthServiceTests
    {
        private Mock<IRepositoryDB<AuthUser, string>> _mockAuthRepo;
        private Mock<IRepositoryDB<User, int>> _mockUserRepo;
        private Mock<IRepositoryDB<Seller, int>> _mockSellerRepo;
        private Mock<IRepositoryDB<Role, int>> _mockRoleRepo;
        private Mock<IRepositoryDB<UserRole, int>> _mockUserRoleRepo;
        private Mock<IRepositoryDB<Address, int>> _mockAddressRepo;
        private Mock<IRepositoryDB<PeopleStatusMaster, int>> _mockPeopleStatusRepo;
        private Mock<ITokenService> _mockTokenService;
        private Mock<IMapper> _mockMapper;
        private AuthService _authService;
        private ILog _logger;
        private QuitQEcomContext _context;

        [SetUp]
        public void Setup()
        {
            // Create in-memory database for testing with unique name for each test
            var options = new DbContextOptionsBuilder<QuitQEcomContext>()
                .UseInMemoryDatabase(databaseName: $"TestAuthService_{Guid.NewGuid()}")
                .Options;
            _context = new QuitQEcomContext(options);

            _mockAuthRepo = new Mock<IRepositoryDB<AuthUser, string>>();
            _mockUserRepo = new Mock<IRepositoryDB<User, int>>();
            _mockSellerRepo = new Mock<IRepositoryDB<Seller, int>>();
            _mockRoleRepo = new Mock<IRepositoryDB<Role, int>>();
            _mockUserRoleRepo = new Mock<IRepositoryDB<UserRole, int>>();
            _mockAddressRepo = new Mock<IRepositoryDB<Address, int>>();
            _mockPeopleStatusRepo = new Mock<IRepositoryDB<PeopleStatusMaster, int>>();
            _mockTokenService = new Mock<ITokenService>();
            _mockMapper = new Mock<IMapper>();
            _logger = LogManager.GetLogger(typeof(AuthServiceTests));

            _authService = new AuthService(
                _mockAuthRepo.Object,
                _mockUserRepo.Object,
                _mockSellerRepo.Object,
                _mockRoleRepo.Object,
                _mockUserRoleRepo.Object,
                _mockAddressRepo.Object,
                _mockPeopleStatusRepo.Object,
                _mockTokenService.Object,
                _mockMapper.Object
            );
        }

        [Test]
        public async Task Login_ReturnsLoginResponseDTO_WhenValidCredentials()
        {
            // Arrange
            var loginDTO = new LoginRequestDTO { Username = "testuser", Password = "testpass" };
            
            // Create proper password hash for testing
            using var hmac = new HMACSHA512();
            var passwordHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(loginDTO.Password));
            var passwordSalt = hmac.Key;
            
            var authUser = new AuthUser 
            { 
                Username = "testuser", 
                Password = passwordHash,
                HashKey = passwordSalt,
                Role = "Buyer",
                RefId = 1
            };
            var user = new User { UserId = 1, UserName = "testuser" };
            var token = "test-token";

            _mockAuthRepo.Setup(repo => repo.Get(loginDTO.Username))
                        .ReturnsAsync(authUser);
            
            // Use the in-memory database context for queryable operations
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            
            _mockUserRepo.Setup(repo => repo.GetQueryable())
                        .Returns(_context.Users.AsQueryable());
            
            _mockTokenService.Setup(service => service.GenerateToken(It.IsAny<User>()))
                           .Returns(token);

            // Act
            var result = await _authService.Login(loginDTO);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(loginDTO.Username, result.Username);
            Assert.AreEqual(token, result.Token);
            Assert.AreEqual(authUser.Role, result.Role);
        }

        [Test]
        public async Task Login_ThrowsUnauthorizedAccessException_WhenInvalidUsername()
        {
            // Arrange
            var loginDTO = new LoginRequestDTO { Username = "invaliduser", Password = "testpass" };

            _mockAuthRepo.Setup(repo => repo.Get(loginDTO.Username))
                        .ReturnsAsync((AuthUser)null);

            // Act & Assert
            Assert.ThrowsAsync<Exceptions.UnauthorizedAccessException>(async () => await _authService.Login(loginDTO));
        }

        [Test]
        public async Task Register_ReturnsLoginResponseDTO_WhenValidUserRegistration()
        {
            // Arrange
            var registerDTO = new RegisterUserRequestDTO 
            { 
                Username = "newuser", 
                Email = "newuser@test.com", 
                Password = "testpass",
                AddressId = 1
            };
            var peopleStatus = new PeopleStatusMaster { StatusId = 5, StatusName = "Active" };
            var role = new Role { RoleId = 1, RoleName = "Buyer" };
            var authUser = new AuthUser { Username = "newuser", RefId = 2, Role = "Buyer" }; // Set Role to "Buyer"
            var user = new User { UserId = 2, UserName = "newuser" };
            var token = "test-token";

            // Setup all required mocks
            _mockAuthRepo.Setup(repo => repo.Get(registerDTO.Username))
                        .ReturnsAsync((AuthUser)null);
            _mockUserRepo.Setup(repo => repo.GetAll())
                        .ReturnsAsync(new List<User>());
            _mockAddressRepo.Setup(repo => repo.Get(registerDTO.AddressId.Value))
                           .ReturnsAsync(new Address { AddressId = 1 });
            _mockPeopleStatusRepo.Setup(repo => repo.Get(5))
                                .ReturnsAsync(peopleStatus);
            _mockAuthRepo.Setup(repo => repo.Add(It.IsAny<AuthUser>()))
                        .ReturnsAsync(authUser);
            _mockUserRepo.Setup(repo => repo.Add(It.IsAny<User>()))
                        .ReturnsAsync(user);
            _mockAuthRepo.Setup(repo => repo.Update(It.IsAny<AuthUser>()))
                        .ReturnsAsync(authUser);
            _mockRoleRepo.Setup(repo => repo.GetAll())
                        .ReturnsAsync(new List<Role> { role });
            _mockUserRoleRepo.Setup(repo => repo.Add(It.IsAny<UserRole>()))
                            .ReturnsAsync(new UserRole());
            
            // Use the in-memory database context for queryable operations
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            
            _mockUserRepo.Setup(repo => repo.GetQueryable())
                        .Returns(_context.Users.AsQueryable());
            
            _mockTokenService.Setup(service => service.GenerateToken(It.IsAny<User>()))
                           .Returns(token);

            // Setup mapper for User mapping
            _mockMapper.Setup(m => m.Map<User>(registerDTO))
                      .Returns(user);

            // Act
            var result = await _authService.Register(registerDTO, "Buyer");

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(registerDTO.Username, result.Username);
            Assert.AreEqual(token, result.Token);
            Assert.AreEqual("Buyer", result.Role);
        }

        [Test]
        public async Task Register_ThrowsUserAlreadyExistsException_WhenUsernameExists()
        {
            // Arrange
            var registerDTO = new RegisterUserRequestDTO 
            { 
                Username = "existinguser", 
                Email = "existinguser@test.com", 
                Password = "testpass"
            };
            var existingAuthUser = new AuthUser { Username = "existinguser" };

            _mockAuthRepo.Setup(repo => repo.Get(registerDTO.Username))
                        .ReturnsAsync(existingAuthUser);

            // Act & Assert
            Assert.ThrowsAsync<UserAlreadyExistsException>(async () => await _authService.Register(registerDTO, "Buyer"));
        }

        [TearDown]
        public void Teardown()
        {
            _context?.Dispose();
            _mockAuthRepo = null;
            _mockUserRepo = null;
            _mockSellerRepo = null;
            _mockRoleRepo = null;
            _mockUserRoleRepo = null;
            _mockAddressRepo = null;
            _mockPeopleStatusRepo = null;
            _mockTokenService = null;
            _mockMapper = null;
            _authService = null;
        }
    }
} 