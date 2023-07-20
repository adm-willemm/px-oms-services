using BuildingBlocks.Infrastructure.AttributesManager;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.CaseManagement.Api.DTO.Request;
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
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> CreateCaseDetails([FromBody] CreateCaseDetailsDto request)
        {
            var caseDetailsInput = request.Adapt<CreateCaseDetailsInputModel>();
            var data = await _caseManagementService.CreateCaseDetailsAsync(caseDetailsInput);
            return StatusCode(data.ResponseCode, data);
        }

        /// <summary>
        /// Update case details. 
        /// </summary>
        /// <param name="request">The request body containing case details.</param>
        /// <returns>The result of case details creation.</returns>
        [HttpPut("UpdateCaseDetails")]
        [ServiceFilter(typeof(ValidationFilterAttribute))]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateCaseDetails([FromBody] UpdateCaseDetailsDto request)
        {
            var caseDetailsInput = request.Adapt<UpdateCaseDetailsInputModel>();
            var data = await _caseManagementService.UpdateCaseDetailsAsync(caseDetailsInput);
            return StatusCode(data.ResponseCode, data);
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
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetCRMCaseById([FromQuery] string Id)
        {
            var data = await _caseManagementService.GetCaseByIdAsync(Id);
            return Ok(data);
        }

    }
}
