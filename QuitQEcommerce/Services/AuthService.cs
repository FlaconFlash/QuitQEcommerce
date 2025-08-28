// QuitQEcommerce.Services/AuthService.cs
using AutoMapper;
using QuitQEcommerce.Exceptions;
using QuitQEcommerce.Interfaces;
using QuitQEcommerce.Models;
using QuitQEcommerce.Models.DTOs.Authentication;
using QuitQEcommerce.Models.DTOs.Auth;
using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using log4net;

namespace QuitQEcommerce.Services
{
    public class AuthService : IAuthService
    {
        private readonly IRepositoryDB<AuthUser, string> _authRepo;
        private readonly IRepositoryDB<User, int> _userRepo;
        private readonly IRepositoryDB<Seller, int> _sellerRepo;
        private readonly IRepositoryDB<Role, int> _roleRepo;
        private readonly IRepositoryDB<UserRole, int> _userRoleRepo;
        private readonly IRepositoryDB<Address, int> _addressRepo;
        private readonly IRepositoryDB<PeopleStatusMaster, int> _peopleStatusRepo;
        private readonly ITokenService _tokenService;
        private readonly IMapper _mapper;
        private readonly ILog _logger;

        public AuthService(IRepositoryDB<AuthUser, string> authRepo,
                           IRepositoryDB<User, int> userRepo,
                           IRepositoryDB<Seller, int> sellerRepo,
                           IRepositoryDB<Role, int> roleRepo,
                           IRepositoryDB<UserRole, int> userRoleRepo,
                           IRepositoryDB<Address, int> addressRepo,
                           IRepositoryDB<PeopleStatusMaster, int> peopleStatusRepo,
                           ITokenService tokenService,
                           IMapper mapper)
        {
            _authRepo = authRepo;
            _userRepo = userRepo;
            _sellerRepo = sellerRepo;
            _roleRepo = roleRepo;
            _userRoleRepo = userRoleRepo;
            _addressRepo = addressRepo;
            _peopleStatusRepo = peopleStatusRepo;
            _tokenService = tokenService;
            _mapper = mapper;
            _logger = LogManager.GetLogger(typeof(AuthService));
        }

        public async Task<LoginResponseDTO> Register<T>(T registerDTO, string role) where T : class
        {
            var username = GetUsernameFromRegisterDTO(registerDTO);
            var email = GetEmailFromRegisterDTO(registerDTO);
            
            _logger.Info($"Starting registration process for username: {username} with role: {role}");

            var existingAuthUser = await _authRepo.Get(username);
            if (existingAuthUser != null)
            {
                _logger.Warn($"Registration failed: User with username '{username}' already exists");
                throw new UserAlreadyExistsException($"User with username '{username}' already exists.");
            }

            // Check if email already exists in User or Seller table
            if (registerDTO is RegisterUserRequestDTO userDto)
            {
                var existingUser = (await _userRepo.GetAll()).FirstOrDefault(u => u.Email == userDto.Email);
                if (existingUser != null)
                {
                    _logger.Warn($"Registration failed: User with email '{userDto.Email}' already exists");
                    throw new UserAlreadyExistsException($"User with email '{userDto.Email}' already exists.");
                }
            }
            else if (registerDTO is RegisterSellerRequestDTO sellerDto)
            {
                var existingSeller = (await _sellerRepo.GetAll()).FirstOrDefault(s => s.Email == sellerDto.Email);
                if (existingSeller != null)
                {
                    _logger.Warn($"Registration failed: Seller with email '{sellerDto.Email}' already exists");
                    throw new UserAlreadyExistsException($"Seller with email '{sellerDto.Email}' already exists.");
                }
            }
            else if (registerDTO is RegisterAdminDTO adminDto)
            {
                var existingAdminUser = (await _userRepo.GetAll()).FirstOrDefault(u => u.Email == adminDto.Email);
                if (existingAdminUser != null)
                {
                    _logger.Warn($"Registration failed: Admin with email '{adminDto.Email}' already exists");
                    throw new UserAlreadyExistsException($"Admin with email '{adminDto.Email}' already exists.");
                }
            }

            // AddressId validation
            if (registerDTO is RegisterUserRequestDTO registerUserDTO)
            {
                if (registerUserDTO.AddressId.HasValue && await _addressRepo.Get(registerUserDTO.AddressId.Value) == null)
                {
                    _logger.Warn($"Registration failed: Address with ID {registerUserDTO.AddressId} not found");
                    throw new NoSuchEntityException($"Address with ID {registerUserDTO.AddressId} not found.");
                }
            }
            else if (registerDTO is RegisterSellerRequestDTO registerSellerDTO)
            {
                if (registerSellerDTO.AddressId.HasValue && await _addressRepo.Get(registerSellerDTO.AddressId.Value) == null)
                {
                    _logger.Warn($"Registration failed: Address with ID {registerSellerDTO.AddressId} not found");
                    throw new NoSuchEntityException($"Address with ID {registerSellerDTO.AddressId} not found.");
                }
            }

            int peopleStatusId = GetPeopleStatusIdFromRole(role);
            if (await _peopleStatusRepo.Get(peopleStatusId) == null)
            {
                _logger.Warn($"Registration failed: People Status with ID {peopleStatusId} not found for role '{role}'");
                throw new NoSuchEntityException($"People Status with ID {peopleStatusId} not found for role '{role}'.");
            }

            // Storing password securely 
            using var hmac = new HMACSHA512();
            var passwordHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(GetPasswordFromRegisterDTO(registerDTO)));
            var passwordSalt = hmac.Key;

            AuthUser authUser = new AuthUser
            {
                Username = username,
                Password = passwordHash,
                HashKey = passwordSalt,
                Role = role
            };

            var registeredAuthUser = await _authRepo.Add(authUser);
            _logger.Info($"AuthUser created successfully for username: {username}");

            int refId = 0;
            // Creates user or seller based on the role
            if (role == "Buyer" && registerDTO is RegisterUserRequestDTO buyerRegisterDTO)
            {
                User user = _mapper.Map<User>(buyerRegisterDTO);
                user.UserStatus = peopleStatusId;
                var registeredUser = await _userRepo.Add(user);
                refId = registeredUser.UserId;
                _logger.Info($"User created successfully with ID: {refId}");
            }
            else if (role == "Seller" && registerDTO is RegisterSellerRequestDTO sellerRegisterDTO)
            {
                Seller seller = _mapper.Map<Seller>(sellerRegisterDTO);
                seller.SellerStatus = peopleStatusId;
                var registeredSeller = await _sellerRepo.Add(seller);
                refId = registeredSeller.SellerId;
                _logger.Info($"Seller created successfully with ID: {refId}");
            }
            else if (role == "Admin" && registerDTO is RegisterAdminDTO adminRegisterDTO)
            {
                // Manually create User object for Admin
                User user = new User
                {
                    UserName = adminRegisterDTO.Username,
                    Email = adminRegisterDTO.Email,
                    PhoneNumber = null,
                    Gender = null,
                    AddressId = null,
                    UserStatus = peopleStatusId
                };
                var registeredUser = await _userRepo.Add(user);
                refId = registeredUser.UserId;
                _logger.Info($"Admin user created successfully with ID: {refId}");
            }
            else
            {
                _logger.Error($"Invalid registration DTO type or role mismatch for username: {username}");
                throw new ArgumentException("Invalid registration DTO type or role mismatch.");
            }

            registeredAuthUser.RefId = refId;
            await _authRepo.Update(registeredAuthUser);

            var roleEntity = (await _roleRepo.GetAll()).FirstOrDefault(r => r.RoleName == role);
            if (roleEntity == null)
            {
                _logger.Error($"Role '{role}' not found in the database for username: {username}");
                throw new NoSuchEntityException($"Role '{role}' not found in the database. Please ensure roles are seeded.");
            }

            UserRole userRole = new UserRole
            {
                UserId = refId,
                RoleId = roleEntity.RoleId
            };
            await _userRoleRepo.Add(userRole);
            _logger.Info($"UserRole created successfully for user ID: {refId} with role: {role}");

            // Corrected line for Register method
            var userForToken = await _userRepo.GetQueryable()
                                              .Where(u => u.UserId == refId)
                                              .Include(u => u.UserRoles)!
                                                  .ThenInclude(ur => ur.Role)
                                              .FirstOrDefaultAsync();

            if (userForToken == null)
            {
                _logger.Error($"Failed to retrieve user for token generation after registration for username: {username}");
                throw new Exception("Failed to retrieve user for token generation after registration.");
            }

            var token = _tokenService.GenerateToken(userForToken);
            _logger.Info($"Registration completed successfully for username: {username} with role: {role}");

            return new LoginResponseDTO
            {
                Username = registeredAuthUser.Username,
                Token = token,
                Role = registeredAuthUser.Role,
                RefId = registeredAuthUser.RefId
            };
        }

        public async Task<LoginResponseDTO> Login(LoginRequestDTO loginDTO)
        {
            _logger.Info($"Login attempt for username: {loginDTO.Username} from IP: {GetClientIP()}");

            var authUser = await _authRepo.Get(loginDTO.Username);
            if (authUser == null)
            {
                _logger.Warn($"Login failed: Invalid username '{loginDTO.Username}' from IP: {GetClientIP()}");
                throw new Exceptions.UnauthorizedAccessException("Invalid username or password.");
            }

            _logger.Debug($"Found AuthUser for username: {loginDTO.Username}, Role: {authUser.Role}, RefId: {authUser.RefId}");

            // Reconstruction of HMACSHA512
            using var hmac = new HMACSHA512(authUser.HashKey);
            var computedHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(loginDTO.Password));

            // Comparing the password byte by byte
            for (int i = 0; i < computedHash.Length; i++)
            {
                if (computedHash[i] != authUser.Password[i])
                {
                    _logger.Warn($"Login failed: Invalid password for username '{loginDTO.Username}' from IP: {GetClientIP()}");
                    throw new Exceptions.UnauthorizedAccessException("Invalid username or password.");
                }
            }

            _logger.Debug($"Password validation successful for username: {loginDTO.Username}");

            User? userForToken = null;
            if (authUser.RefId.HasValue)
            {
                _logger.Debug($"Retrieving user details for RefId: {authUser.RefId.Value}");
                userForToken = await _userRepo.GetQueryable()
                                              .Where(u => u.UserId == authUser.RefId.Value)
                                              .Include(u => u.UserRoles)!
                                                  .ThenInclude(ur => ur.Role)
                                              .FirstOrDefaultAsync();
                
                if (userForToken != null)
                {
                    _logger.Debug($"Found user details for username: {loginDTO.Username}, UserId: {userForToken.UserId}, Email: {userForToken.Email}");
                }
                else
                {
                    _logger.Warn($"User details not found for RefId: {authUser.RefId.Value}, using fallback user object");
                }
            }
            else
            {
                _logger.Warn($"No RefId found for username: {loginDTO.Username}, using fallback user object");
            }

            var token = _tokenService.GenerateToken(userForToken ?? new User
            {
                UserId = authUser.RefId ?? 0,
                UserName = authUser.Username,
                // Ensure UserRoles is initialized for TokenService to work for this fallback
                UserRoles = new List<UserRole> { new UserRole { Role = new Role { RoleName = authUser.Role } } }
            });

            _logger.Info($"Login successful for username: {loginDTO.Username}, Role: {authUser.Role}, RefId: {authUser.RefId} from IP: {GetClientIP()}");

            return new LoginResponseDTO
            {
                Username = authUser.Username,
                Token = token,
                Role = authUser.Role,
                RefId = authUser.RefId
            };
        }

        // Helper methods
        private string GetUsernameFromRegisterDTO<T>(T dto) where T : class
        {
            if (dto is RegisterUserRequestDTO userDto) return userDto.Username;
            if (dto is RegisterSellerRequestDTO sellerDto) return sellerDto.Username;
            if (dto is RegisterAdminDTO adminDto) return adminDto.Username;
            throw new ArgumentException("Unknown registration DTO type.");
        }

        private string GetPasswordFromRegisterDTO<T>(T dto) where T : class
        {
            if (dto is RegisterUserRequestDTO userDto) return userDto.Password;
            if (dto is RegisterSellerRequestDTO sellerDto) return sellerDto.Password;
            if (dto is RegisterAdminDTO adminDto) return adminDto.Password;
            throw new ArgumentException("Unknown registration DTO type.");
        }

        private string GetEmailFromRegisterDTO<T>(T dto) where T : class
        {
            if (dto is RegisterUserRequestDTO userDto) return userDto.Email;
            if (dto is RegisterSellerRequestDTO sellerDto) return sellerDto.Email;
            if (dto is RegisterAdminDTO adminDto) return adminDto.Email;
            throw new ArgumentException("Unknown registration DTO type.");
        }

        private int GetPeopleStatusIdFromRole(string role)
        {
            return role switch
            {
                "Buyer" => 5,  // statusId for Buyer
                "Seller" => 6,
                "Admin" => 1,
                _ => throw new ArgumentException($"Unknown role: {role}")
            };
        }

        // Helper method to get client IP (for logging purposes)
        private string GetClientIP()
        {
            try
            {
                // This is a placeholder - in a real application, you'd get this from HttpContext
                // For now, return a placeholder value
                return "Unknown";
            }
            catch
            {
                return "Unknown";
            }
        }
    }
}
