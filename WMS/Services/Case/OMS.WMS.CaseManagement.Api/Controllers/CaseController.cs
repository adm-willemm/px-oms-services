using BuildingBlocks.Infrastructure.AttributesManager;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.CaseManagement.Service.Models.Requests;
using OMS.WMS.CaseManagement.Service.Models.Responses;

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
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(typeof(Guid), StatusCodes.Status200OK)]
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
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(OMSResponse))]
        [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(OMSResponse))]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(CrmOutputPaginatedData))]
        public async Task<IActionResult> GetCRMCasesByFilters([FromQuery] GetCaseByFiltersInputModel request)
        {
            var data = await _caseManagementService.GetCasesByFilterAsync(request);
            return StatusCode(data.ResponseCode, data);
        }

        /// <summary>
        /// Get a CRM case by its ID.
        /// </summary>
        /// <param name="Id">The ID of the CRM case.</param>
        /// <returns>The CRM case.</returns>
        [HttpGet("GetCRMCaseById")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(OMSResponse))]
        [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(OMSResponse))]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(CrmCaseOutputModel))]
        public async Task<IActionResult> GetCRMCaseById([FromQuery] string Id)
        {
            var data = await _caseManagementService.GetCaseByIdAsync(Id);
            return StatusCode(data.ResponseCode, data);
        }
         
        /// <summary>
        /// Assigns Case to team and user
        /// </summary>
        /// <param name="request">The request body containing case assign.</param>
        /// <returns>The result of case assignment.</returns>
        [HttpPost("AssignCase")]  
        [ServiceFilter(typeof(ValidationFilterAttribute))]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AssignCase([FromBody] AssignCaseDto request)
        {
            var model = request.Adapt<AssignCaseInputModel>();
            var data = await _caseManagementService.AssignCaseAsync(model); 
            return StatusCode(data.ResponseCode, data);
        }

        /// <summary>
        /// Creates case details.
        /// </summary>
        /// <param name="request">The request body containing case note.</param>
        /// <returns>The result of case note addition.</returns>
        [HttpPost("AddCaseNote")]
        [ServiceFilter(typeof(ValidationFilterAttribute))]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddCaseNote([FromBody] AddCaseNoteDto request) 
        { 
            var caseDetailsInput = request.Adapt<AddCaseNoteInputModel>();
            var data = await _caseManagementService.AddCaseNoteAsync(caseDetailsInput);
            return StatusCode(data.ResponseCode, data); 
        }

        /// Get a CRM case Overview by its ID.
        /// </summary>
        /// <param name="Id">The ID of the CRM case.</param>
        /// <returns>The CRM case Overview.</returns>
        [HttpGet("GetCaseOverviewByCaseId")] 
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(OMSResponse))]
        [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(OMSResponse))]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(CrmCaseOverviewOutputModel))]
        public async Task<IActionResult> GetCaseOverviewById(Guid CaseId)
        {
            var data = await _caseManagementService.GetCaseOverviewByIdAsync(CaseId);
            return StatusCode(data.ResponseCode, data);
        }
    }
}
