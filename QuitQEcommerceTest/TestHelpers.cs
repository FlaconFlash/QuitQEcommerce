using QuitQEcommerce.Models;
using QuitQEcommerce.Models.DTOs.Auth;
using QuitQEcommerce.Models.DTOs.Authentication;
using System.Security.Cryptography;
using System.Text;

namespace QuitQEcommerce.Tests
{
    public static class TestHelpers
    {
        /// <summary>
        /// Creates a test user with valid data
        /// </summary>
        public static User CreateTestUser(int userId = 1, string username = "testuser", string email = "test@example.com")
        {
            return new User
            {
                UserId = userId,
                UserName = username,
                Email = email,
                PhoneNumber = "1234567890",
                Gender = "Male",
                AddressId = 1,
                UserStatus = 5
            };
        }

        /// <summary>
        /// Creates a test AuthUser with valid data
        /// </summary>
        public static AuthUser CreateTestAuthUser(string username = "testuser", string role = "Buyer", int refId = 1)
        {
            using var hmac = new HMACSHA512();
            var passwordHash = hmac.ComputeHash(Encoding.UTF8.GetBytes("testpass"));
            var passwordSalt = hmac.Key;

            return new AuthUser
            {
                Username = username,
                Password = passwordHash,
                HashKey = passwordSalt,
                Role = role,
                RefId = refId
            };
        }

        /// <summary>
        /// Creates a test login request DTO
        /// </summary>
        public static LoginRequestDTO CreateTestLoginRequest(string username = "testuser", string password = "testpass")
        {
            return new LoginRequestDTO
            {
                Username = username,
                Password = password
            };
        }

        /// <summary>
        /// Creates a test register user request DTO
        /// </summary>
        public static RegisterUserRequestDTO CreateTestRegisterUserRequest(
            string username = "newuser", 
            string email = "newuser@example.com", 
            string password = "testpass",
            int? addressId = 1)
        {
            return new RegisterUserRequestDTO
            {
                Username = username,
                Email = email,
                Password = password,
                PhoneNumber = "1234567890",
                Gender = "Male",
                AddressId = addressId
            };
        }

        /// <summary>
        /// Creates a test register seller request DTO
        /// </summary>
        public static RegisterSellerRequestDTO CreateTestRegisterSellerRequest(
            string username = "newseller",
            string email = "newseller@example.com",
            string password = "testpass",
            string sellerName = "Test Company",
            int? addressId = 1)
        {
            return new RegisterSellerRequestDTO
            {
                Username = username,
                Email = email,
                Password = password,
                SellerName = sellerName, // Fixed property name
                PhoneNumber = "1234567890",
                AddressId = addressId
            };
        }

        /// <summary>
        /// Creates a test register admin request DTO
        /// </summary>
        public static RegisterAdminDTO CreateTestRegisterAdminRequest(
            string username = "newadmin",
            string email = "newadmin@example.com",
            string password = "testpass")
        {
            return new RegisterAdminDTO
            {
                Username = username,
                Email = email,
                Password = password
            };
        }

        /// <summary>
        /// Creates a test login response DTO
        /// </summary>
        public static LoginResponseDTO CreateTestLoginResponse(
            string username = "testuser",
            string token = "test-token",
            string role = "Buyer",
            int refId = 1)
        {
            return new LoginResponseDTO
            {
                Username = username,
                Token = token,
                Role = role,
                RefId = refId
            };
        }

        /// <summary>
        /// Creates a test address
        /// </summary>
        public static Address CreateTestAddress(int addressId = 1)
        {
            return new Address
            {
                AddressId = addressId,
                DoorNumber = "123",
                StreetName = "Test Street",
                BuildingName = "Test Building",
                CityId = 1,
                Zipcode = "12345",
                Status = 1
            };
        }

        /// <summary>
        /// Creates a test role
        /// </summary>
        public static Role CreateTestRole(int roleId = 1, string roleName = "Buyer")
        {
            return new Role
            {
                RoleId = roleId,
                RoleName = roleName
            };
        }

        /// <summary>
        /// Creates a test people status master
        /// </summary>
        public static PeopleStatusMaster CreateTestPeopleStatus(int statusId = 5, string statusName = "Active")
        {
            return new PeopleStatusMaster
            {
                StatusId = statusId,
                StatusName = statusName
            };
        }

        /// <summary>
        /// Creates a test seller
        /// </summary>
        public static Seller CreateTestSeller(int sellerId = 1, string sellerName = "Test Company")
        {
            return new Seller
            {
                SellerId = sellerId,
                SellerName = sellerName, // Fixed property name
                Email = "seller@example.com",
                PhoneNumber = "1234567890",
                AddressId = 1,
                SellerStatus = 6
            };
        }

        /// <summary>
        /// Creates a test user role
        /// </summary>
        public static UserRole CreateTestUserRole(int userId = 1, int roleId = 1)
        {
            return new UserRole
            {
                UserId = userId,
                RoleId = roleId,
                Role = CreateTestRole(roleId, "Buyer")
            };
        }

        /// <summary>
        /// Validates that a login response has the expected structure
        /// </summary>
        public static void ValidateLoginResponse(LoginResponseDTO response, string expectedUsername, string expectedRole)
        {
            Assert.IsNotNull(response, "Login response should not be null");
            Assert.AreEqual(expectedUsername, response.Username, "Username should match expected value");
            Assert.AreEqual(expectedRole, response.Role, "Role should match expected value");
            Assert.IsNotNull(response.Token, "Token should not be null");
            Assert.IsNotEmpty(response.Token, "Token should not be empty");
            Assert.IsTrue(response.RefId > 0, "RefId should be greater than 0");
        }

        /// <summary>
        /// Validates that an exception is of the expected type
        /// </summary>
        public static void ValidateException<T>(Exception exception, string expectedMessage = null) where T : Exception
        {
            Assert.IsInstanceOf<T>(exception, $"Exception should be of type {typeof(T).Name}");
            if (!string.IsNullOrEmpty(expectedMessage))
            {
                Assert.AreEqual(expectedMessage, exception.Message, "Exception message should match expected value");
            }
        }

        /// <summary>
        /// Creates a list of test users
        /// </summary>
        public static List<User> CreateTestUserList(int count = 3)
        {
            var users = new List<User>();
            for (int i = 1; i <= count; i++)
            {
                users.Add(CreateTestUser(i, $"user{i}", $"user{i}@example.com"));
            }
            return users;
        }

        /// <summary>
        /// Creates a list of test roles
        /// </summary>
        public static List<Role> CreateTestRoleList()
        {
            return new List<Role>
            {
                CreateTestRole(1, "Buyer"),
                CreateTestRole(2, "Seller"),
                CreateTestRole(3, "Admin")
            };
        }
    }
} 