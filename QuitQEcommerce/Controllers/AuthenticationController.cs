// QuitQEcommerce.Controllers/AuthenticationController.cs
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QuitQEcommerce.Interfaces;
using QuitQEcommerce.Models.DTOs.Authentication;
using QuitQEcommerce.Models.DTOs.Auth;
using QuitQEcommerce.Models;
using QuitQEcommerce.Exceptions; // Ensure this namespace contains UnauthorizedAccessException
using Microsoft.Extensions.Logging;

namespace QuitQEcommerce.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthenticationController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly ILogger<AuthenticationController> _logger;

        public AuthenticationController(IAuthService authService, ILogger<AuthenticationController> logger)
        {
            _authService = authService;
            _logger = logger;
        }

        [HttpPost("register/user")]
        [ProducesResponseType(typeof(LoginResponseDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> RegisterUser([FromBody] RegisterUserRequestDTO registerUserDTO)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var result = await _authService.Register(registerUserDTO, "Buyer");
                return Ok(result);
            }
            catch (UserAlreadyExistsException uaee)
            {
                _logger.LogWarning(uaee, "User registration failed: User with username '{Username}' or email '{Email}' already exists.", registerUserDTO.Username, registerUserDTO.Email);
                return Conflict(new ErrorModel(409, uaee.Message));
            }
            catch (NoSuchEntityException nsee)
            {
                _logger.LogWarning(nsee, "User registration failed: Dependent entity not found (e.g., AddressId {AddressId}).", registerUserDTO.AddressId);
                return BadRequest(new ErrorModel(400, nsee.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred during user registration for username '{Username}'.", registerUserDTO.Username);
                return StatusCode(StatusCodes.Status500InternalServerError, new ErrorModel(500, "An unexpected error occurred during registration. Please try again later."));
            }
        }

        [HttpPost("register/seller")]
        [ProducesResponseType(typeof(LoginResponseDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> RegisterSeller([FromBody] RegisterSellerRequestDTO registerSellerDTO)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var result = await _authService.Register(registerSellerDTO, "Seller");
                return Ok(result);
            }
            catch (UserAlreadyExistsException uaee)
            {
                _logger.LogWarning(uaee, "Seller registration failed: Seller with username '{Username}' or email '{Email}' already exists.", registerSellerDTO.Username, registerSellerDTO.Email);
                return Conflict(new ErrorModel(409, uaee.Message));
            }
            catch (NoSuchEntityException nsee)
            {
                _logger.LogWarning(nsee, "Seller registration failed: Dependent entity not found (e.g., AddressId {AddressId}).", registerSellerDTO.AddressId);
                return BadRequest(new ErrorModel(400, nsee.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred during seller registration for username '{Username}'.", registerSellerDTO.Username);
                return StatusCode(StatusCodes.Status500InternalServerError, new ErrorModel(500, "An unexpected error occurred during registration. Please try again later."));
            }
        }

        [HttpPost("register/admin")]
        [ProducesResponseType(typeof(LoginResponseDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> RegisterAdmin([FromBody] RegisterAdminDTO registerAdminDTO)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var result = await _authService.Register(registerAdminDTO, "Admin");
                return Ok(result);
            }
            catch (UserAlreadyExistsException uaee)
            {
                _logger.LogWarning(uaee, "Admin registration failed: Admin with username '{Username}' or email '{Email}' already exists.", registerAdminDTO.Username, registerAdminDTO.Email);
                return Conflict(new ErrorModel(409, uaee.Message));
            }
            catch (NoSuchEntityException nsee)
            {
                _logger.LogWarning(nsee, "Admin registration failed: Dependent entity not found: {Message}.", nsee.Message);
                return BadRequest(new ErrorModel(400, nsee.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred during admin registration for username '{Username}'.", registerAdminDTO.Username);
                return StatusCode(StatusCodes.Status500InternalServerError, new ErrorModel(500, "An unexpected error occurred during registration. Please try again later."));
            }
        }


        [HttpPost("login")]
        [ProducesResponseType(typeof(LoginResponseDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Login([FromBody] LoginRequestDTO loginDTO)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var result = await _authService.Login(loginDTO);
                return Ok(result);
            }
            catch (Exceptions.UnauthorizedAccessException uae) // Changed here
            {
                _logger.LogWarning(uae, "Login failed for username '{Username}': {Message}", loginDTO.Username, uae.Message);
                return Unauthorized(new ErrorModel(401, uae.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred during login for username '{Username}'.", loginDTO.Username);
                return StatusCode(StatusCodes.Status500InternalServerError, new ErrorModel(500, "An unexpected error occurred. Please try again later."));
            }
        }
    }
}