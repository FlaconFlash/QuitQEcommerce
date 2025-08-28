using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QuitQEcommerce.Exceptions;
using QuitQEcommerce.Interfaces;
using QuitQEcommerce.Models.DTOs.Address;
using QuitQEcommerce.Models.DTOs.Common;
using QuitQEcommerce.Models.DTOs.Region;
using QuitQEcommerce.Models;
using System.Security.Claims;
using System.Collections.Generic;
using System.Threading.Tasks;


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
        [AllowAnonymous]
        [ProducesResponseType(typeof(ICollection<CountryDTO>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllCountries()
        {
            var countries = await _addressService.GetAllCountries();
            return Ok(countries);
        }

        [HttpGet("states/{countryId}")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ICollection<StateDTO>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetStatesByCountry(int countryId)
        {
            var states = await _addressService.GetStatesByCountry(countryId);
            return Ok(states);
        }

        [HttpGet("cities/{stateId}")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ICollection<CityDTO>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetCitiesByState(int stateId)
        {
            var cities = await _addressService.GetCitiesByState(stateId);
            return Ok(cities);
        }

        [HttpPost("address")]
        [AllowAnonymous] // Add this line here to allow unauthenticated users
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

                if (role == "User" || role == "Seller")
                {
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

        // NEW: Endpoints for managing master location data
        [HttpPost("country")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AddCountry([FromBody] AddCountryDTO countryDTO)
        {
            var newCountry = await _addressService.AddCountry(countryDTO);
            return Ok(newCountry);
        }

        [HttpPut("country")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateCountry([FromBody] CountryDTO countryDTO)
        {
            var updatedCountry = await _addressService.UpdateCountry(countryDTO);
            return Ok(updatedCountry);
        }

        [HttpDelete("country/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteCountry(int id)
        {
            var result = await _addressService.DeleteCountry(id);
            return Ok(result);
        }

        [HttpPost("state")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AddState([FromBody] AddStateDTO stateDTO)
        {
            var newState = await _addressService.AddState(stateDTO);
            return Ok(newState);
        }

        [HttpPut("state")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateState([FromBody] StateDTO stateDTO)
        {
            var updatedState = await _addressService.UpdateState(stateDTO);
            return Ok(updatedState);
        }

        [HttpDelete("state/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteState(int id)
        {
            var result = await _addressService.DeleteState(id);
            return Ok(result);
        }

        [HttpPost("city")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AddCity([FromBody] AddCityDTO cityDTO)
        {
            var newCity = await _addressService.AddCity(cityDTO);
            return Ok(newCity);
        }

        [HttpPut("city")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateCity([FromBody] CityDTO cityDTO)
        {
            var updatedCity = await _addressService.UpdateCity(cityDTO);
            return Ok(updatedCity);
        }

        [HttpDelete("city/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteCity(int id)
        {
            var result = await _addressService.DeleteCity(id);
            return Ok(result);
        }
    }
}