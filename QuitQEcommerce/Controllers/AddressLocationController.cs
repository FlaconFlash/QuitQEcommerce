using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QuitQEcommerce.Exceptions;
using QuitQEcommerce.Interfaces;
using QuitQEcommerce.Models.DTOs.Address;
using QuitQEcommerce.Models.DTOs.Common;
using QuitQEcommerce.Models;
using System.Security.Claims;


namespace QuitQEcommerce.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // All authenticated users can access, but actions are restricted by roles/ownership
    public class AddressLocationController : ControllerBase
    {
        private readonly IAddressService _addressService;
        private readonly ILogger<AddressLocationController> _logger;

        public AddressLocationController(IAddressService addressService, ILogger<AddressLocationController> logger)
        {
            _addressService = addressService;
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

        [HttpGet("countries")]
        [AllowAnonymous] // Anyone can get list of countries
        [ProducesResponseType(typeof(ICollection<StatusDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAllCountries()
        {
            try
            {
                var countries = await _addressService.GetAllCountries();
                return Ok(countries);
            }
            catch (NoEntriesInCollectionException neice)
            {
                _logger.LogInformation(neice, "No countries found.");
                return NotFound(new ErrorModel(404, neice.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred while getting all countries.");
                return StatusCode(StatusCodes.Status500InternalServerError, new ErrorModel(500, "An unexpected error occurred. Please try again later."));
            }
        }

        [HttpGet("states/{countryId}")]
        [AllowAnonymous] // Anyone can get states by country
        [ProducesResponseType(typeof(ICollection<StatusDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetStatesByCountry(int countryId)
        {
            try
            {
                var states = await _addressService.GetStatesByCountry(countryId);
                return Ok(states);
            }
            catch (NoEntriesInCollectionException neice)
            {
                _logger.LogInformation(neice, "No states found for country ID {CountryId}.", countryId);
                return NotFound(new ErrorModel(404, neice.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred while getting states for country ID {CountryId}.", countryId);
                return StatusCode(StatusCodes.Status500InternalServerError, new ErrorModel(500, "An unexpected error occurred. Please try again later."));
            }
        }

        [HttpGet("cities/{stateId}")]
        [AllowAnonymous] // Anyone can get cities by state
        [ProducesResponseType(typeof(ICollection<StatusDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetCitiesByState(int stateId)
        {
            try
            {
                var cities = await _addressService.GetCitiesByState(stateId);
                return Ok(cities);
            }
            catch (NoEntriesInCollectionException neice)
            {
                _logger.LogInformation(neice, "No cities found for state ID {StateId}.", stateId);
                return NotFound(new ErrorModel(404, neice.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred while getting cities for state ID {StateId}.", stateId);
                return StatusCode(StatusCodes.Status500InternalServerError, new ErrorModel(500, "An unexpected error occurred. Please try again later."));
            }
        }

        [HttpPost("address")]
        [Authorize(Roles = "User,Seller,Admin")] // Users, sellers, and admins can add addresses
        [ProducesResponseType(typeof(AddressDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddAddress([FromBody] AddAddressDTO addressDTO)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                // No specific ownership check needed here as users/sellers add addresses for themselves.
                // The Address entity itself doesn't have a UserId/SellerId directly.
                // It's linked to User/Seller profile.
                var newAddress = await _addressService.AddAddress(addressDTO);
                return Ok(newAddress);
            }
            catch (NoSuchEntityException nsee)
            {
                _logger.LogWarning(nsee, "City with ID {CityId} not found when adding address.", addressDTO.CityId);
                return NotFound(new ErrorModel(404, nsee.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred while adding an address.");
                return StatusCode(StatusCodes.Status500InternalServerError, new ErrorModel(500, "An unexpected error occurred. Please try again later."));
            }
        }

        [HttpPut("address")]
        [Authorize(Roles = "User,Seller,Admin")] // Users, sellers, and admins can update addresses
        [ProducesResponseType(typeof(AddressDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status403Forbidden)] // If user/seller tries to update another's address
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateAddress([FromBody] AddressDTO addressDTO)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var existingAddress = await _addressService.GetAddressById(addressDTO.AddressId);

                string role = GetUserRoleFromToken();
                int tokenRefId = GetUserIdFromToken();

                // Check ownership:
                // This is a complex point. Addresses are generic and can be used by multiple users/sellers
                // if not tied directly to one. If an address is unique to a user/seller,
                // you would need to fetch the User/Seller entity that uses this address and check its ID.
                // Assuming for now that Address objects are intended to be associated with a single User/Seller
                // or are general-purpose. If general, then only admin should update, or specific ownership check needed.
                // For simplicity, for User/Seller, we'd need to verify that this address ID is linked to their profile.
                // If it's a shared address, only Admin can update.
                // Let's assume for now, for non-admins, they can only update addresses linked to their profile.
                // This requires fetching the User/Seller and checking if AddressId matches their AddressId.
                // This logic is not directly in AddressService or AddressRepository.
                // It would require additional service logic.
                // For demonstration, will allow Admins to update any, others restricted for now if not tied.

                if (role == "User" || role == "Seller")
                {
                    // This is a placeholder for a real ownership check.
                    // A proper implementation would check if this address.AddressId is the User.AddressId or Seller.AddressId
                    // associated with the tokenRefId. Without this, users/sellers could update any address.
                    // To avoid over-permission, explicitly forbid if not admin.
                    _logger.LogWarning("{Role} user {TokenRefId} attempted to update address {AddressId} without clear ownership check.", role, tokenRefId, addressDTO.AddressId);
                    return StatusCode(StatusCodes.Status403Forbidden, new ErrorModel(403, "You are not authorized to update this address. (Ownership check not fully implemented for non-admin roles)"));
                }


                var updatedAddress = await _addressService.UpdateAddress(addressDTO);
                return Ok(updatedAddress);
            }
            catch (NoSuchEntityException nsee)
            {
                _logger.LogWarning(nsee, "Address with ID {AddressId} not found for update.", addressDTO.AddressId);
                return NotFound(new ErrorModel(404, nsee.Message));
            }
            catch (Exceptions.UnauthorizedAccessException uae)
            {
                _logger.LogError(uae, "Authorization error during UpdateAddress for address ID {AddressId}.", addressDTO.AddressId);
                return StatusCode(StatusCodes.Status401Unauthorized, new ErrorModel(401, uae.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred while updating address with ID {AddressId}.", addressDTO.AddressId);
                return StatusCode(StatusCodes.Status500InternalServerError, new ErrorModel(500, "An unexpected error occurred. Please try again later."));
            }
        }

        [HttpDelete("address/{addressId}")]
        [Authorize(Roles = "User,Seller,Admin")] // Users, sellers, and admins can delete addresses
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status403Forbidden)] // If user/seller tries to delete another's address
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteAddress(int addressId)
        {
            try
            {
                var existingAddress = await _addressService.GetAddressById(addressId); // Check if exists first for error message

                string role = GetUserRoleFromToken();
                int tokenRefId = GetUserIdFromToken();

                // Similar ownership check needed for deletion as for update.
                if (role == "User" || role == "Seller")
                {
                    _logger.LogWarning("{Role} user {TokenRefId} attempted to delete address {AddressId} without clear ownership check.", role, tokenRefId, addressId);
                    return StatusCode(StatusCodes.Status403Forbidden, new ErrorModel(403, "You are not authorized to delete this address. (Ownership check not fully implemented for non-admin roles)"));
                }

                var result = await _addressService.DeleteAddress(addressId);
                if (!result)
                {
                    _logger.LogWarning("Address with ID {AddressId} was not deleted, possibly due to underlying issues.", addressId);
                    return StatusCode(StatusCodes.Status500InternalServerError, new ErrorModel(500, "Failed to delete address."));
                }
                return Ok(result);
            }
            catch (NoSuchEntityException nsee)
            {
                _logger.LogWarning(nsee, "Address with ID {AddressId} not found for deletion.", addressId);
                return NotFound(new ErrorModel(404, nsee.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred while deleting address with ID {AddressId}.", addressId);
                return StatusCode(StatusCodes.Status500InternalServerError, new ErrorModel(500, "An unexpected error occurred. Please try again later."));
            }
        }
    }
}