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
using Microsoft.Extensions.Logging;
using System.Linq;

namespace QuitQEcommerce.Services
{
    public class AuthService : IAuthService  //implemet Iauth services
    {
        //private readonly for dependancy injection
        private readonly IRepositoryDB<AuthUser, string> _authRepo;
        private readonly IRepositoryDB<User, int> _userRepo;
        private readonly IRepositoryDB<Seller, int> _sellerRepo;
        private readonly IRepositoryDB<Role, int> _roleRepo;
        private readonly IRepositoryDB<UserRole, int> _userRoleRepo;
        private readonly IRepositoryDB<Address, int> _addressRepo;
        private readonly IRepositoryDB<PeopleStatusMaster, int> _peopleStatusRepo;
        private readonly ITokenService _tokenService;
        private readonly IMapper _mapper;
        private readonly ILogger<AuthService> _logger;

        //constructor injection
        public AuthService(IRepositoryDB<AuthUser, string> authRepo,
                           IRepositoryDB<User, int> userRepo,
                           IRepositoryDB<Seller, int> sellerRepo,
                           IRepositoryDB<Role, int> roleRepo,
                           IRepositoryDB<UserRole, int> userRoleRepo,
                           IRepositoryDB<Address, int> addressRepo,
                           IRepositoryDB<PeopleStatusMaster, int> peopleStatusRepo,
                           ITokenService tokenService,
                           IMapper mapper,
                           ILogger<AuthService> logger)
        {
            //assigning 
            _authRepo = authRepo;
            _userRepo = userRepo;
            _sellerRepo = sellerRepo;
            _roleRepo = roleRepo;
            _userRoleRepo = userRoleRepo;
            _addressRepo = addressRepo;
            _peopleStatusRepo = peopleStatusRepo;
            _tokenService = tokenService;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<LoginResponseDTO> Register<T>(T registerDTO, string role) where T : class //genric method for differnet users
        {
            var username = GetUsernameFromRegisterDTO(registerDTO);  //retrives common data from dot's
            var email = GetEmailFromRegisterDTO(registerDTO);
            
            var existingAuthUser = await _authRepo.Get(username);
            if (existingAuthUser != null)
            {
                throw new UserAlreadyExistsException($"User with username '{username}' already exists.");
            }

            // Check if email already exists in User or Seller table
            if (registerDTO is RegisterUserRequestDTO userDto)
            {
                var existingUser = (await _userRepo.GetAll()).FirstOrDefault(u => u.Email == userDto.Email);
                if (existingUser != null)
                {
                    throw new UserAlreadyExistsException($"User with email '{userDto.Email}' already exists.");
                }
            }
            else if (registerDTO is RegisterSellerRequestDTO sellerDto)
            {
                var existingSeller = (await _sellerRepo.GetAll()).FirstOrDefault(s => s.Email == sellerDto.Email);
                if (existingSeller != null)
                {
                    throw new UserAlreadyExistsException($"Seller with email '{sellerDto.Email}' already exists.");
                }
            }
            else if (registerDTO is RegisterAdminDTO adminDto)
            {
                var existingAdminUser = (await _userRepo.GetAll()).FirstOrDefault(u => u.Email == adminDto.Email);
                if (existingAdminUser != null)
                {
                    throw new UserAlreadyExistsException($"Admin with email '{adminDto.Email}' already exists.");
                }
            }

            // AddressId validation
            if (registerDTO is RegisterUserRequestDTO registerUserDTO)
            {
                if (registerUserDTO.AddressId.HasValue && await _addressRepo.Get(registerUserDTO.AddressId.Value) == null)
                {
                    throw new NoSuchEntityException($"Address with ID {registerUserDTO.AddressId} not found.");
                }
            }
            else if (registerDTO is RegisterSellerRequestDTO registerSellerDTO)
            {
                if (registerSellerDTO.AddressId.HasValue && await _addressRepo.Get(registerSellerDTO.AddressId.Value) == null)
                {
                    throw new NoSuchEntityException($"Address with ID {registerSellerDTO.AddressId} not found.");
                }
            }


            int peopleStatusId = GetPeopleStatusIdFromRole(role);
            if (await _peopleStatusRepo.Get(peopleStatusId) == null)
            {
                throw new NoSuchEntityException($"People Status with ID {peopleStatusId} not found for role '{role}'.");
            }

            //storing password's securily 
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

            int refId = 0;
            //creates user or seller based on the role
            if (role == "Buyer" && registerDTO is RegisterUserRequestDTO buyerRegisterDTO)
            {
                User user = _mapper.Map<User>(buyerRegisterDTO);
                user.UserStatus = peopleStatusId;
                var registeredUser = await _userRepo.Add(user);
                refId = registeredUser.UserId;
            }
            else if (role == "Seller" && registerDTO is RegisterSellerRequestDTO sellerRegisterDTO)
            {
                Seller seller = _mapper.Map<Seller>(sellerRegisterDTO);
                seller.SellerStatus = peopleStatusId;
                var registeredSeller = await _sellerRepo.Add(seller);
                refId = registeredSeller.SellerId;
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
            }
            else
            {
                throw new ArgumentException("Invalid registration DTO type or role mismatch.");
            }

            registeredAuthUser.RefId = refId;
            await _authRepo.Update(registeredAuthUser);

            var roleEntity = (await _roleRepo.GetAll()).FirstOrDefault(r => r.RoleName == role);
            if (roleEntity == null)
            {
                throw new NoSuchEntityException($"Role '{role}' not found in the database. Please ensure roles are seeded.");
            }

            UserRole userRole = new UserRole
            {
                UserId = refId,
                RoleId = roleEntity.RoleId
            };
            await _userRoleRepo.Add(userRole);


            // Corrected line for Register method
            var userForToken = await _userRepo.GetQueryable()
                                              .Where(u => u.UserId == refId)
                                              .Include(u => u.UserRoles)!
                                                  .ThenInclude(ur => ur.Role)
                                              .FirstOrDefaultAsync();

            if (userForToken == null)
            {
                throw new Exception("Failed to retrieve user for token generation after registration.");
            }

            var token = _tokenService.GenerateToken(userForToken);

            return new LoginResponseDTO
            {
                Username = registeredAuthUser.Username,
                Token = token,
                Role = registeredAuthUser.Role,
                RefId = registeredAuthUser.RefId
            };
        }

        //User login
        public async Task<LoginResponseDTO> Login(LoginRequestDTO loginDTO)
        {
            var authUser = await _authRepo.Get(loginDTO.Username); //retrives record from db
            if (authUser == null)
            {
                throw new Exceptions.UnauthorizedAccessException("Invalid username or password.");
            }
            //reconstrcution of HMASCSH512
            using var hmac = new HMACSHA512(authUser.HashKey);
            var computedHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(loginDTO.Password));

            //comparing the passwrod byte by byte
            for (int i = 0; i < computedHash.Length; i++)
            {
                if (computedHash[i] != authUser.Password[i])
                {
                    throw new Exceptions.UnauthorizedAccessException("Invalid username or password.");
                }
            }

            User? userForToken = null;
            if (authUser.RefId.HasValue)
            {
 
                userForToken = await _userRepo.GetQueryable()
                                              .Where(u => u.UserId == authUser.RefId.Value)
                                              .Include(u => u.UserRoles)!
                                                  .ThenInclude(ur => ur.Role)
                                              .FirstOrDefaultAsync();
            }

            var token = _tokenService.GenerateToken(userForToken ?? new User
            {
                UserId = authUser.RefId ?? 0,
                UserName = authUser.Username,
                // Ensure UserRoles is initialized for TokenService to work for this fallback
                UserRoles = new List<UserRole> { new UserRole { Role = new Role { RoleName = authUser.Role } } }
            });

            return new LoginResponseDTO
            {
                Username = authUser.Username,
                Token = token,
                Role = authUser.Role,
                RefId = authUser.RefId
            };
        }

        //helper methods
        private string GetUsernameFromRegisterDTO<T>(T dto) where T : class
        {
            // Checks the type of the DTO and returns 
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
            //switch for returning peoplestatusmaster
            return role switch
            {
                "Buyer" => 5,  //statusId for Buyer
                "Seller" => 6,
                "Admin" => 1,
                _ => throw new ArgumentException($"Unknown role: {role}")
            };
        }
    }
}
