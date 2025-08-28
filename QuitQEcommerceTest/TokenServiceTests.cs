using NUnit.Framework;
using Moq;
using QuitQEcommerce.Services;
using QuitQEcommerce.Models;
using QuitQEcommerce.Models.DTOs.Authentication;
using log4net;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;

namespace QuitQEcommerce.Tests
{
    public class TokenServiceTests
    {
        private TokenService _tokenService;
        private IConfiguration _configuration;
        private ILog _logger;
        private Mock<ILogger<TokenService>> _mockLogger;

        [SetUp]
        public void Setup()
        {
            _logger = LogManager.GetLogger(typeof(TokenServiceTests));
            _mockLogger = new Mock<ILogger<TokenService>>();
            
            // Create configuration with JWT settings - using a longer key for HMAC-SHA512
            var inMemorySettings = new Dictionary<string, string> {
                {"JWT:SecretKey", "YourSuperSecretKeyThatIsAtLeast64CharactersLongForHMACSHA512Algorithm"},
                {"JWT:Issuer", "QuitQEcommerce"},
                {"JWT:Audience", "QuitQEcommerceUsers"},
                {"JWT:DurationInMinutes", "60"}
            };

            _configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(inMemorySettings)
                .Build();

            _tokenService = new TokenService(_configuration, _mockLogger.Object);
        }

        [Test]
        public void GenerateToken_ReturnsValidToken_WhenValidUserProvided()
        {
            // Arrange
            var user = new User
            {
                UserId = 1,
                UserName = "testuser",
                Email = "test@example.com"
            };

            // Act
            var token = _tokenService.GenerateToken(user);

            // Assert
            Assert.IsNotNull(token);
            Assert.IsNotEmpty(token);
            Assert.IsTrue(token.Length > 100); // JWT tokens are typically long
        }

        [Test]
        public void GenerateToken_ReturnsDifferentTokens_ForDifferentUsers()
        {
            // Arrange
            var user1 = new User { UserId = 1, UserName = "user1", Email = "user1@example.com" };
            var user2 = new User { UserId = 2, UserName = "user2", Email = "user2@example.com" };

            // Act
            var token1 = _tokenService.GenerateToken(user1);
            var token2 = _tokenService.GenerateToken(user2);

            // Assert
            Assert.IsNotNull(token1);
            Assert.IsNotNull(token2);
            Assert.AreNotEqual(token1, token2);
        }

        [Test]
        public void GenerateToken_ReturnsSameToken_ForSameUser()
        {
            // Arrange
            var user = new User { UserId = 1, UserName = "testuser", Email = "test@example.com" };

            // Act
            var token1 = _tokenService.GenerateToken(user);
            var token2 = _tokenService.GenerateToken(user);

            // Assert
            Assert.IsNotNull(token1);
            Assert.IsNotNull(token2);
            Assert.AreEqual(token1, token2);
        }

        [Test]
        public void GenerateToken_ThrowsException_WhenUserIsNull()
        {
            // Arrange
            User user = null;

            // Act & Assert
            Assert.Throws<NullReferenceException>(() => _tokenService.GenerateToken(user));
        }

        [Test]
        public void GenerateToken_ThrowsException_WhenConfigurationIsInvalid()
        {
            // Arrange
            var invalidConfiguration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string> {
                    {"JWT:SecretKey", "ShortKey"}, // Too short key
                    {"JWT:Issuer", "TestIssuer"},
                    {"JWT:Audience", "TestAudience"},
                    {"JWT:DurationInMinutes", "60"}
                })
                .Build();

            var invalidTokenService = new TokenService(invalidConfiguration, _mockLogger.Object);
            var user = new User { UserId = 1, UserName = "testuser" };

            // Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() => invalidTokenService.GenerateToken(user));
        }

        [Test]
        public void GenerateToken_IncludesUserClaims_WhenUserHasRoles()
        {
            // Arrange
            var user = new User
            {
                UserId = 1,
                UserName = "testuser",
                Email = "test@example.com",
                UserRoles = new List<UserRole>
                {
                    new UserRole
                    {
                        Role = new Role { RoleName = "Buyer" }
                    },
                    new UserRole
                    {
                        Role = new Role { RoleName = "Admin" }
                    }
                }
            };

            // Act
            var token = _tokenService.GenerateToken(user);

            // Assert
            Assert.IsNotNull(token);
            Assert.IsNotEmpty(token);
        }

        [Test]
        public void GenerateToken_WorksWithMinimalUserData()
        {
            // Arrange
            var user = new User
            {
                UserId = 1,
                UserName = "minimaluser"
                // No email, no roles
            };

            // Act
            var token = _tokenService.GenerateToken(user);

            // Assert
            Assert.IsNotNull(token);
            Assert.IsNotEmpty(token);
        }

        [Test]
        public void GenerateToken_HandlesSpecialCharactersInUsername()
        {
            // Arrange
            var user = new User
            {
                UserId = 1,
                UserName = "test.user@domain.com",
                Email = "test@example.com"
            };

            // Act
            var token = _tokenService.GenerateToken(user);

            // Assert
            Assert.IsNotNull(token);
            Assert.IsNotEmpty(token);
        }

        [TearDown]
        public void Teardown()
        {
            _tokenService = null;
            _configuration = null;
            _mockLogger = null;
        }
    }
} 