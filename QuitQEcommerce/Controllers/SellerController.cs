// QuitQEcommerce/Controllers/SellerController.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QuitQEcommerce.Exceptions;
using QuitQEcommerce.Interfaces;
using QuitQEcommerce.Models.DTOs.Seller;
using System.Security.Claims;
using QuitQEcommerce.Models;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using System;

namespace QuitQEcommerce.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Seller,Admin")]
    public class SellerController : ControllerBase
    {
        private readonly ISellerService _sellerService;
        private readonly ILogger<SellerController> _logger;

        public SellerController(ISellerService sellerService, ILogger<SellerController> logger)
        {
            _sellerService = sellerService;
            _logger = logger;
        }

        private int GetSellerIdFromToken()
        {
            var sellerIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (sellerIdClaim == null)
            {
                throw new Exceptions.UnauthorizedAccessException("Seller ID claim not found in token.");
            }
            return int.Parse(sellerIdClaim.Value);
        }

        private string GetUserRoleFromToken()
        {
            return User.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;
        }

        private int GetUserIdFromTokenForLogging()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim != null && User.IsInRole("Admin"))
            {
                return int.Parse(userIdClaim.Value);
            }
            return -1;
        }

        [HttpGet("all")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(ICollection<SellerProfileDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetAllSellers()
        {
            try
            {
                var sellers = await _sellerService.GetAllSellers();
                return Ok(sellers);
            }
            catch (NoEntriesInCollectionException neice)
            {
                _logger.LogInformation(neice, "No sellers found.");
                return NotFound(new ErrorModel(404, neice.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred while getting all sellers.");
                return StatusCode(StatusCodes.Status500InternalServerError, new ErrorModel(500, "An unexpected error occurred. Please try again later."));
            }
        }


        [HttpGet("{sellerId}")]
        [ProducesResponseType(typeof(SellerProfileDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetSellerProfile(int sellerId)
        {
            try
            {
                string role = GetUserRoleFromToken();
                int tokenSellerId = GetSellerIdFromToken();

                if (role == "Admin")
                {
                    _logger.LogInformation("Admin user {AdminId} accessing seller profile for ID {SellerId}.", GetUserIdFromTokenForLogging(), sellerId);
                }
                else if (role == "Seller")
                {
                    if (tokenSellerId != sellerId)
                    {
                        _logger.LogWarning("Seller {TokenSellerId} attempted to access profile of seller {RequestedSellerId}.", tokenSellerId, sellerId);
                        return StatusCode(StatusCodes.Status403Forbidden, new ErrorModel(403, "You are not authorized to view this seller's profile."));
                    }
                }
                else
                {
                    return StatusCode(StatusCodes.Status403Forbidden, new ErrorModel(403, "Access forbidden for your role."));
                }

                var sellerProfile = await _sellerService.GetSellerProfile(sellerId);
                return Ok(sellerProfile);
            }
            catch (NoSuchEntityException nsee)
            {
                _logger.LogWarning(nsee, "Seller profile with ID {SellerId} not found.", sellerId);
                return NotFound(new ErrorModel(404, nsee.Message));
            }
            catch (Exceptions.UnauthorizedAccessException uae)
            {
                _logger.LogError(uae, "Authorization error while getting seller profile for ID {SellerId}.", sellerId);
                return StatusCode(StatusCodes.Status401Unauthorized, new ErrorModel(401, uae.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred while getting seller profile for ID {SellerId}.", sellerId);
                return StatusCode(StatusCodes.Status500InternalServerError, new ErrorModel(500, "An unexpected error occurred. Please try again later."));
            }
        }

        [HttpPut]
        [ProducesResponseType(typeof(SellerProfileDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateSellerProfile([FromBody] UpdateSellerDTO sellerDTO)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                string role = GetUserRoleFromToken();
                var tokenSellerId = GetSellerIdFromToken();

                if (role == "Admin")
                {
                    _logger.LogInformation("Admin user {AdminId} updating seller profile for ID {SellerId}.", GetUserIdFromTokenForLogging(), sellerDTO.SellerId);
                }
                else if (role == "Seller")
                {
                    if (tokenSellerId != sellerDTO.SellerId)
                    {
                        _logger.LogWarning("Seller {TokenSellerId} attempted to update profile of seller {RequestedSellerId}.", tokenSellerId, sellerDTO.SellerId);
                        return StatusCode(StatusCodes.Status403Forbidden, new ErrorModel(403, "You are not authorized to update this seller's profile."));
                    }
                }
                else
                {
                    return StatusCode(StatusCodes.Status403Forbidden, new ErrorModel(403, "Access forbidden for your role."));
                }

                var updatedProfile = await _sellerService.UpdateSellerProfile(sellerDTO);
                return Ok(updatedProfile);
            }
            catch (NoSuchEntityException nsee)
            {
                _logger.LogWarning(nsee, "Seller profile with ID {SellerId} not found for update.", sellerDTO.SellerId);
                return NotFound(new ErrorModel(404, nsee.Message));
            }
            catch (Exceptions.UnauthorizedAccessException uae)
            {
                _logger.LogError(uae, "Authorization error while updating seller profile for ID {SellerId}.", sellerDTO.SellerId);
                return StatusCode(StatusCodes.Status401Unauthorized, new ErrorModel(401, uae.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred while updating seller profile for ID {SellerId}.", sellerDTO.SellerId);
                return StatusCode(StatusCodes.Status500InternalServerError, new ErrorModel(500, "An unexpected error occurred. Please try again later."));
            }
        }

        [HttpDelete("{sellerId}")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteSeller(int sellerId)
        {
            try
            {
                string role = GetUserRoleFromToken();
                var tokenSellerId = GetSellerIdFromToken();

                if (role == "Admin")
                {
                    _logger.LogInformation("Admin user {AdminId} attempting to delete seller profile for ID {SellerId}.", tokenSellerId, sellerId);
                }
                else if (role == "Seller")
                {
                    if (tokenSellerId != sellerId)
                    {
                        _logger.LogWarning("Seller {TokenSellerId} attempted to delete profile of seller {RequestedSellerId}.", tokenSellerId, sellerId);
                        return StatusCode(StatusCodes.Status403Forbidden, new ErrorModel(403, "You are not authorized to delete this seller's profile."));
                    }
                }
                else
                {
                    return StatusCode(StatusCodes.Status403Forbidden, new ErrorModel(403, "Access forbidden for your role."));
                }

                var result = await _sellerService.DeleteSeller(sellerId);
                if (!result)
                {
                    _logger.LogWarning("Seller with ID {SellerId} was not deleted, possibly due to underlying issues.", sellerId);
                    return StatusCode(StatusCodes.Status500InternalServerError, new ErrorModel(500, "Failed to delete seller."));
                }
                return Ok(result);
            }
            catch (NoSuchEntityException nsee)
            {
                _logger.LogWarning(nsee, "Seller with ID {SellerId} not found for deletion.", sellerId);
                return NotFound(new ErrorModel(404, nsee.Message));
            }
            catch (Exceptions.UnauthorizedAccessException uae)
            {
                _logger.LogError(uae, "Authorization error while deleting seller profile for ID {SellerId}.", sellerId);
                return StatusCode(StatusCodes.Status401Unauthorized, new ErrorModel(401, uae.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred while deleting seller profile for ID {SellerId}.", sellerId);
                return StatusCode(StatusCodes.Status500InternalServerError, new ErrorModel(500, "An unexpected error occurred. Please try again later."));
            }
        }
    }
}