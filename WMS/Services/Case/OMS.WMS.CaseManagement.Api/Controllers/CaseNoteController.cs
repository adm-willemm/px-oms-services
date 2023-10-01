using BuildingBlocks.Infrastructure.AttributesManager;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.CaseManagement.Api.Filters;
using OMS.WMS.CaseManagement.Api.Request;
using OMS.WMS.CaseManagement.Service.Infrastructure.Commands.CrmCase;
using OMS.WMS.CaseManagement.Service.Infrastructure.Queries.CrmCase;
using OMS.WMS.CaseManagement.Service.Models.Input;
using OMS.WMS.CaseManagement.Service.Models.Output;

namespace OMS.WMS.CaseManagement.Api.Controllers
{
    //[Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class CaseNoteController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CaseNoteController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Creates case details.
        /// </summary>
        /// <param name="request">The request body containing case note.</param>
        /// <returns>The result of case note addition.</returns>
        [HttpPost("AddCaseNote")]
        [ServiceFilter(typeof(ValidationFilter))]
        [ServiceFilter(typeof(ValidateCaseExistsFilter))]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddCaseNote([FromBody] AddCaseNoteRequest request)
        {
            var caseNoteInput = request.Adapt<AddCaseNoteInputModel>();
            var data = await _mediator.Send(new AddCaseNoteCommand(caseNoteInput)); 
            return StatusCode(data.ResponseCode, data);
        }

        /// <summary>
        /// Creates case details.
        /// </summary>
        /// <param name="request">The request body containing case note.</param>
        /// <returns>The result of case note update.</returns>
        [HttpPut("EditCaseNote")]
        [ServiceFilter(typeof(ValidationFilter))]
        [ServiceFilter(typeof(ValidateCaseNoteExistsFilter))]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateCaseNote([FromBody] UpdateCaseNoteRequest request)
        {
            var caseNoteInput = request.Adapt<UpdateCaseNoteInputModel>();
            var data = await _mediator.Send(new UpdateCaseNoteCommand(caseNoteInput));
            return StatusCode(data.ResponseCode, data);
        }

        /// <summary>
        /// Creates case details.
        /// </summary>
        /// <param name="request">The request body containing case note.</param>
        /// <returns>The result of case note deletion.</returns>
        [HttpDelete("DeleteCaseNote")]
        [ServiceFilter(typeof(ValidationFilter))]
        [ServiceFilter(typeof(ValidateCaseNoteExistsFilter))]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteCaseNote([FromQuery] DeleteCaseNoteRequest request)
        {
            var model = request.Adapt<DeleteCaseNoteInputModel>();
            var data = await _mediator.Send(new DeleteCaseNoteCommand(model));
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
            var data = await _mediator.Send(new GetCaseNoteByIdQuery(Id));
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
            var data = await _mediator.Send(new GetCaseNotesByCaseIdQuery(CaseId));
            return StatusCode(data.ResponseCode, data);
        }
    }
}
