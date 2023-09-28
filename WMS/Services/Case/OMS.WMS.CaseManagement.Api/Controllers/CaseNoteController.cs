using BuildingBlocks.Infrastructure.AttributesManager;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.CaseManagement.Service.Models.Requests;
using OMS.WMS.CaseManagement.Service.Models.Responses;

namespace OMS.WMS.CaseManagement.Api.Controllers
{
    //[Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class CaseNoteController : ControllerBase
    {
        private readonly ICaseManagementService _caseManagementService;

        public CaseNoteController(ICaseManagementService caseManagementService)
        {
            _caseManagementService = caseManagementService;
        }

        /// <summary>
        /// Creates case details.
        /// </summary>
        /// <param name="request">The request body containing case note.</param>
        /// <returns>The result of case note addition.</returns>
        [HttpPost("AddCaseNote")]
        [ServiceFilter(typeof(ValidationFilter))]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddCaseNote([FromBody] AddCaseNoteDto request)
        {
            var caseNoteInput = request.Adapt<AddCaseNoteInputModel>();
            var data = await _caseManagementService.AddCaseNoteAsync(caseNoteInput);
            return StatusCode(data.ResponseCode, data);
        }

        /// <summary>
        /// Creates case details.
        /// </summary>
        /// <param name="request">The request body containing case note.</param>
        /// <returns>The result of case note update.</returns>
        [HttpPut("EditCaseNote")]
        [ServiceFilter(typeof(ValidationFilter))]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateCaseNote([FromBody] UpdateCaseNoteDto request)
        {
            var caseNoteInput = request.Adapt<UpdateCaseNoteInputModel>();
            var data = await _caseManagementService.UpdateCaseNoteAsync(caseNoteInput);
            return StatusCode(data.ResponseCode, data);
        }

        /// <summary>
        /// Creates case details.
        /// </summary>
        /// <param name="request">The request body containing case note.</param>
        /// <returns>The result of case note deletion.</returns>
        [HttpDelete("DeleteCaseNote")]
        [ServiceFilter(typeof(ValidationFilter))]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteCaseNote([FromQuery] DeleteCaseNoteDto request)
        {
            var model = request.Adapt<DeleteCaseNoteInputModel>();
            var data = await _caseManagementService.DeleteCaseNoteAsync(model);
            return StatusCode(data.ResponseCode, data);
        }

        /// <summary>
        /// Get a CRM Case Note by its ID.
        /// </summary>
        /// <param name="Id">The ID of the CRM Case Note.</param>
        /// <returns>The CRM Case Note.</returns>
        [HttpGet("GetCaseNoteById")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(OMSResponse))]
        [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(OMSResponse))]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(CrmCaseNoteOutputModel))]
        public async Task<IActionResult> GetCaseNoteById([FromQuery] Guid Id)
        {
            var data = await _caseManagementService.GetCaseNoteByIdAsync(Id);
            return StatusCode(data.ResponseCode, data);
        }

        /// <summary>
        /// Get a CRM Case Note by Crm Case ID. 
        /// </summary>
        /// <param name="CaseId">The ID of the CRM Case Note.</param>
        /// <returns>The CRM Case Notes.</returns>
        [HttpGet("GetCaseNotesByCaseId")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(OMSResponse))]
        [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(OMSResponse))]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(List<CrmCaseNoteOutputModel>))]
        public async Task<IActionResult> GetCaseNotesByCaseId([FromQuery] Guid CaseId)
        {
            var data = await _caseManagementService.GetCaseNotesByCaseIdAsync(CaseId);
            return StatusCode(data.ResponseCode, data);
        }
    }
}
