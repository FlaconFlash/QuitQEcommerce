using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QuitQEcommerce.Exceptions;
using QuitQEcommerce.Interfaces;
using QuitQEcommerce.Models.DTOs.Common;
using QuitQEcommerce.Models;

namespace QuitQEcommerce.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class StatusMasterController : ControllerBase
    {
        private readonly IStatusService _statusService;
        private readonly ILogger<StatusMasterController> _logger;

        public StatusMasterController(IStatusService statusService, ILogger<StatusMasterController> logger)
        {
            _statusService = statusService;
            _logger = logger;
        }

        [HttpGet("general")]
        [ProducesResponseType(typeof(ICollection<StatusDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAllStatusMasters()
        {
            try
            {
                var statuses = await _statusService.GetAllStatusMasters();
                return Ok(statuses);
            }
            catch (NoEntriesInCollectionException neice)
            {
                _logger.LogInformation(neice, "No general statuses found.");
                return NotFound(new ErrorModel(404, neice.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred while getting all general statuses.");
                return StatusCode(StatusCodes.Status500InternalServerError, new ErrorModel(500, "An unexpected error occurred. Please try again later."));
            }
        }

        [HttpGet("people")]
        [ProducesResponseType(typeof(ICollection<StatusDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAllPeopleStatusMasters()
        {
            try
            {
                var statuses = await _statusService.GetAllPeopleStatusMasters();
                return Ok(statuses);
            }
            catch (NoEntriesInCollectionException neice)
            {
                _logger.LogInformation(neice, "No people statuses found.");
                return NotFound(new ErrorModel(404, neice.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred while getting all people statuses.");
                return StatusCode(StatusCodes.Status500InternalServerError, new ErrorModel(500, "An unexpected error occurred. Please try again later."));
            }
        }

        [HttpGet("products")]
        [ProducesResponseType(typeof(ICollection<StatusDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAllProductStatusMasters()
        {
            try
            {
                var statuses = await _statusService.GetAllProductStatusMasters();
                return Ok(statuses);
            }
            catch (NoEntriesInCollectionException neice)
            {
                _logger.LogInformation(neice, "No product statuses found.");
                return NotFound(new ErrorModel(404, neice.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred while getting all product statuses.");
                return StatusCode(StatusCodes.Status500InternalServerError, new ErrorModel(500, "An unexpected error occurred. Please try again later."));
            }
        }

        [HttpGet("orders")]
        [ProducesResponseType(typeof(ICollection<StatusDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAllOrderStatusMasters()
        {
            try
            {
                var statuses = await _statusService.GetAllOrderStatusMasters();
                return Ok(statuses);
            }
            catch (NoEntriesInCollectionException neice)
            {
                _logger.LogInformation(neice, "No order statuses found.");
                return NotFound(new ErrorModel(404, neice.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred while getting all order statuses.");
                return StatusCode(StatusCodes.Status500InternalServerError, new ErrorModel(500, "An unexpected error occurred. Please try again later."));
            }
        }

        // NEW: Public endpoint for product statuses, allows all users to access status names.
        [HttpGet("products/public")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ICollection<StatusDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ErrorModel), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetProductStatusesPublic()
        {
            try
            {
                var statuses = await _statusService.GetAllProductStatusMasters();
                return Ok(statuses);
            }
            catch (NoEntriesInCollectionException neice)
            {
                _logger.LogInformation(neice, "No product statuses found.");
                return NotFound(new ErrorModel(404, neice.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred while getting product statuses.");
                return StatusCode(StatusCodes.Status500InternalServerError, new ErrorModel(500, "An unexpected error occurred. Please try again later."));
            }
        }
    }
}