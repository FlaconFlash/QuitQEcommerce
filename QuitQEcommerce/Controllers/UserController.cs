// QuitQEcommerce.Controllers/UserController.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QuitQEcommerce.Exceptions;
using QuitQEcommerce.Interfaces;
using QuitQEcommerce.Models.DTOs.User;
using System.Security.Claims;
using QuitQEcommerce.Models;
using Microsoft.Extensions.Logging;

namespace QuitQEcommerce.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "User,Admin")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly ILogger<UserController> _logger;

        public UserController(IUserService userService, ILogger<UserController> logger)
        {
            _userService = userService;
            _logger = logger;
        }

        private int GetUserIdFromToken()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
            {
                throw new Exceptions.UnauthorizedAccessException("User ID claim not found in token.");
            }
            return int.Parse(userIdClaim.Value);
        }

        private string GetUserRoleFromToken()
        {
            return User.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;
        }

        [HttpGet("{userId}")]
        [ProducesResponseType(typeof(UserProfileDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetUserProfile(int userId)
        {
            try
            {
                string role = GetUserRoleFromToken();
                int tokenUserId = GetUserIdFromToken();

                if (role == "Admin")
                {
                    _logger.LogInformation("Admin user {AdminId} accessing user profile for ID {UserId}.", tokenUserId, userId);
                }
                else if (role == "User")
                {
                    if (tokenUserId != userId)
                    {
                        _logger.LogWarning("User {TokenUserId} attempted to access profile of user {RequestedUserId}.", tokenUserId, userId);
                        return StatusCode(StatusCodes.Status403Forbidden, new ErrorModel(403, "You are not authorized to view this user's profile."));
                    }
                }
                else
                {
                    return StatusCode(StatusCodes.Status403Forbidden, new ErrorModel(403, "Access forbidden for your role."));
                }

                var userProfile = await _userService.GetUserProfile(userId);
                return Ok(userProfile);
            }
            catch (NoSuchEntityException nsee)
            {
                _logger.LogWarning(nsee, "User profile with ID {UserId} not found.", userId);
                return NotFound(new ErrorModel(404, nsee.Message));
            }
            catch (Exceptions.UnauthorizedAccessException uae)
            {
                _logger.LogError(uae, "Authorization error while getting user profile for ID {UserId}.", userId);
                return StatusCode(StatusCodes.Status401Unauthorized, new ErrorModel(401, uae.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred while getting user profile for ID {UserId}.", userId);
                return StatusCode(StatusCodes.Status500InternalServerError, new ErrorModel(500, "An unexpected error occurred. Please try again later."));
            }
        }

        [HttpPut]
        [ProducesResponseType(typeof(UserProfileDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateUserProfile([FromBody] UpdateUserDTO userDTO)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                string role = GetUserRoleFromToken();
                var tokenUserId = GetUserIdFromToken();

                if (role == "Admin")
                {
                    _logger.LogInformation("Admin user {AdminId} updating user profile for ID {UserId}.", tokenUserId, userDTO.UserId);
                }
                else if (role == "User")
                {
                    if (tokenUserId != userDTO.UserId)
                    {
                        _logger.LogWarning("User {TokenUserId} attempted to update profile of user {RequestedUserId}.", tokenUserId, userDTO.UserId);
                        return StatusCode(StatusCodes.Status403Forbidden, new ErrorModel(403, "You are not authorized to update this user's profile."));
                    }
                }
                else
                {
                    return StatusCode(StatusCodes.Status403Forbidden, new ErrorModel(403, "Access forbidden for your role."));
                }

                var updatedProfile = await _userService.UpdateUserProfile(userDTO);
                return Ok(updatedProfile);
            }
            catch (NoSuchEntityException nsee)
            {
                _logger.LogWarning(nsee, "User profile with ID {UserId} not found for update.", userDTO.UserId);
                return NotFound(new ErrorModel(404, nsee.Message));
            }
            catch (Exceptions.UnauthorizedAccessException uae)
            {
                _logger.LogError(uae, "Authorization error while updating user profile for ID {UserId}.", userDTO.UserId);
                return StatusCode(StatusCodes.Status401Unauthorized, new ErrorModel(401, uae.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred while updating user profile for ID {UserId}.", userDTO.UserId);
                return StatusCode(StatusCodes.Status500InternalServerError, new ErrorModel(500, "An unexpected error occurred. Please try again later."));
            }
        }

        [HttpDelete("{userId}")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteUser(int userId)
        {
            try
            {
                string role = GetUserRoleFromToken();
                var tokenUserId = GetUserIdFromToken();

                if (role == "Admin")
                {
                    _logger.LogInformation("Admin user {AdminId} attempting to delete user profile for ID {UserId}.", tokenUserId, userId);
                }
                else if (role == "User")
                {
                    if (tokenUserId != userId)
                    {
                        _logger.LogWarning("User {TokenUserId} attempted to delete profile of user {RequestedUserId}.", tokenUserId, userId);
                        return StatusCode(StatusCodes.Status403Forbidden, new ErrorModel(403, "You are not authorized to delete this user's profile."));
                    }
                }
                else
                {
                    return StatusCode(StatusCodes.Status403Forbidden, new ErrorModel(403, "Access forbidden for your role."));
                }

                var result = await _userService.DeleteUser(userId);
                if (!result)
                {
                    _logger.LogWarning("User with ID {UserId} was not deleted, possibly due to underlying issues.", userId);
                    return StatusCode(StatusCodes.Status500InternalServerError, new ErrorModel(500, "Failed to delete user."));
                }
                return Ok(result);
            }
            catch (NoSuchEntityException nsee)
            {
                _logger.LogWarning(nsee, "User with ID {UserId} not found for deletion.", userId);
                return NotFound(new ErrorModel(404, nsee.Message));
            }
            catch (Exceptions.UnauthorizedAccessException uae)
            {
                _logger.LogError(uae, "Authorization error while deleting user profile for ID {UserId}.", userId);
                return StatusCode(StatusCodes.Status401Unauthorized, new ErrorModel(401, uae.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred while deleting user profile for ID {UserId}.", userId);
                return StatusCode(StatusCodes.Status500InternalServerError, new ErrorModel(500, "An unexpected error occurred. Please try again later."));
            }
        }
    }
}