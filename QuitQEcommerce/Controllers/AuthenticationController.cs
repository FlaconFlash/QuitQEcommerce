// QuitQEcommerce.Controllers/AuthenticationController.cs
using log4net;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QuitQEcommerce.Exceptions;
using QuitQEcommerce.Interfaces;
using QuitQEcommerce.Models;
using QuitQEcommerce.Models.DTOs.Auth;
using QuitQEcommerce.Models.DTOs.Authentication;
using QuitQEcommerce.Models.DTOs.Common;

namespace QuitQEcommerce.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthenticationController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly ILog _logger;

        public AuthenticationController(IAuthService authService)
        {
            _authService = authService;
            _logger = LogManager.GetLogger(typeof(AuthenticationController));
        }

        [HttpPost("register/user")]
        [ProducesResponseType(typeof(LoginResponseDTO), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ErrorObjectDTO), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ErrorObjectDTO), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> RegisterUser([FromBody] RegisterUserRequestDTO registerUserDTO)
        {
            try
            {
                _logger.Info($"User registration attempt for username: {registerUserDTO.Username}");
                var result = await _authService.Register(registerUserDTO, "Buyer");
                _logger.Info($"User registration successful for username: {registerUserDTO.Username}");
                return Created("", result);
            }
            catch (UserAlreadyExistsException uaee)
            {
                _logger.Warn($"User registration failed: User with username '{registerUserDTO.Username}' or email '{registerUserDTO.Email}' already exists.", uaee);
                return Conflict(new ErrorObjectDTO { ErrorNumber = 409, ErrorMessage = uaee.Message });
            }
            catch (NoSuchEntityException nsee)
            {
                _logger.Warn($"User registration failed: Dependent entity not found (e.g., AddressId {registerUserDTO.AddressId}).", nsee);
                return BadRequest(new ErrorObjectDTO { ErrorNumber = 400, ErrorMessage = nsee.Message });
            }
            catch (Exception ex)
            {
                _logger.Error($"An unexpected error occurred during user registration for username '{registerUserDTO.Username}'.", ex);
                return BadRequest(new ErrorObjectDTO { ErrorNumber = 500, ErrorMessage = "An unexpected error occurred during registration. Please try again later." });
            }
        }

        [HttpPost("register/seller")]
        [ProducesResponseType(typeof(LoginResponseDTO), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ErrorObjectDTO), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ErrorObjectDTO), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> RegisterSeller([FromBody] RegisterSellerRequestDTO registerSellerDTO)
        {
            try
            {
                _logger.Info($"Seller registration attempt for username: {registerSellerDTO.Username}");
                var result = await _authService.Register(registerSellerDTO, "Seller");
                _logger.Info($"Seller registration successful for username: {registerSellerDTO.Username}");
                return Created("", result);
            }
            catch (UserAlreadyExistsException uaee)
            {
                _logger.Warn($"Seller registration failed: Seller with username '{registerSellerDTO.Username}' or email '{registerSellerDTO.Email}' already exists.", uaee);
                return Conflict(new ErrorObjectDTO { ErrorNumber = 409, ErrorMessage = uaee.Message });
            }
            catch (NoSuchEntityException nsee)
            {
                _logger.Warn($"Seller registration failed: Dependent entity not found (e.g., AddressId {registerSellerDTO.AddressId}).", nsee);
                return BadRequest(new ErrorObjectDTO { ErrorNumber = 400, ErrorMessage = nsee.Message });
            }
            catch (Exception ex)
            {
                _logger.Error($"An unexpected error occurred during seller registration for username '{registerSellerDTO.Username}'.", ex);
                return BadRequest(new ErrorObjectDTO { ErrorNumber = 500, ErrorMessage = "An unexpected error occurred during registration. Please try again later." });
            }
        }

        [HttpPost("register/admin")]
        [ProducesResponseType(typeof(LoginResponseDTO), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ErrorObjectDTO), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ErrorObjectDTO), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> RegisterAdmin([FromBody] RegisterAdminDTO registerAdminDTO)
        {
            try
            {
                _logger.Info($"Admin registration attempt for username: {registerAdminDTO.Username}");
                var result = await _authService.Register(registerAdminDTO, "Admin");
                _logger.Info($"Admin registration successful for username: {registerAdminDTO.Username}");
                return Created("", result);
            }
            catch (UserAlreadyExistsException uaee)
            {
                _logger.Warn($"Admin registration failed: Admin with username '{registerAdminDTO.Username}' or email '{registerAdminDTO.Email}' already exists.", uaee);
                return Conflict(new ErrorObjectDTO { ErrorNumber = 409, ErrorMessage = uaee.Message });
            }
            catch (NoSuchEntityException nsee)
            {
                _logger.Warn($"Admin registration failed: Dependent entity not found: {nsee.Message}.", nsee);
                return BadRequest(new ErrorObjectDTO { ErrorNumber = 400, ErrorMessage = nsee.Message });
            }
            catch (Exception ex)
            {
                _logger.Error($"An unexpected error occurred during admin registration for username '{registerAdminDTO.Username}'.", ex);
                return BadRequest(new ErrorObjectDTO { ErrorNumber = 500, ErrorMessage = "An unexpected error occurred during registration. Please try again later." });
            }
        }

        [HttpPost("login")]
        [ProducesResponseType(typeof(LoginResponseDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorObjectDTO), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErrorObjectDTO), StatusCodes.Status400BadRequest)]
        [EnableCors("DefaultCORS")]

        public async Task<IActionResult> Login([FromBody] LoginRequestDTO loginDTO)
        {
            try
            {
                _logger.Info($"Login attempt for username: {loginDTO.Username}");
                var result = await _authService.Login(loginDTO);
                _logger.Info($"Login successful for username: {loginDTO.Username}");
                return Ok(result);
            }
            catch (Exceptions.UnauthorizedAccessException uae)
            {
                _logger.Warn($"Login failed for username '{loginDTO.Username}': {uae.Message}", uae);
                return Unauthorized(new ErrorObjectDTO { ErrorNumber = 401, ErrorMessage = "Invalid username or password" });
            }
            catch (Exception ex)
            {
                _logger.Error($"An unexpected error occurred during login for username '{loginDTO.Username}'.", ex);
                return BadRequest(new ErrorObjectDTO { ErrorNumber = 500, ErrorMessage = "An unexpected error occurred. Please try again later." });
            }
        }
    }
}