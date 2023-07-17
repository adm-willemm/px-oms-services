using BuildingBlocks.Infrastructure.AttributesManager;
using BuildingBlocks.Infrastructure.ValidationManager;
using Mapster;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.CaseManagement.Api.DTO;
using OMS.WMS.CaseManagement.Api.Infrastructure.Models.Requests;

namespace OMS.WMS.CaseManagement.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CaseController : ControllerBase
    {
        private readonly ICaseManagementService _caseManagementService;

        public CaseController(ICaseManagementService caseManagementService)
        {
            _caseManagementService = caseManagementService;
        }

        /// <summary>
        /// Creates case details.
        /// </summary>
        /// <param name="request">The request body containing case details.</param>
        /// <returns>The result of case details creation.</returns>
        [HttpPost("CreateCaseDetails")]
        [ServiceFilter(typeof(ValidationFilterAttribute))]
        [ProducesResponseType(typeof(CaseDetailsCreationOutputModel), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(CaseDetailsCreationOutputModel), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(CaseDetailsCreationOutputModel), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(CaseDetailsCreationOutputModel), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> CreateCaseDetails([FromBody] CreateCaseDetailsDto request)
        {
            var caseDetailsInput = request.Adapt<CreateCaseDetailsInputModel>();
            var data = await _caseManagementService.CreateCaseDetailsAsync(caseDetailsInput);
            return StatusCode(data.Response.Code, data);
        }


        /// <summary>
        /// Get CRM cases by filters.
        /// </summary>
        /// <param name="request">The case filter request.</param>
        /// <returns>The paginated CRM cases.</returns>
        [HttpGet("GetCRMCasesByFilters")]
        [ProducesResponseType(typeof(CrmCaseOutputModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetCRMCasesByFilters([FromQuery] GetCaseByFiltersInputModel request)
        {
            var data = await _caseManagementService.GetCasesByFilterAsync(request);
            return Ok(data);
        }

        /// <summary>
        /// Get a CRM case by its ID.
        /// </summary>
        /// <param name="Id">The ID of the CRM case.</param>
        /// <returns>The CRM case.</returns>
        [HttpGet("GetCRMCaseById")]
        [ProducesResponseType(typeof(CrmCaseOutputModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetCRMCaseById([FromQuery] string Id)
        {
            var data = await _caseManagementService.GetCaseByIdAsync(Id);
            return Ok(data);
        }

    }
}
