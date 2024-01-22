using Azure.Core;
using OMS.WMS.CaseManagement.Service.Infrastructure.Queries.CrmAddOns;
using OMS.WMS.CaseManagement.Service.Infrastructure.Queries.CrmCase;
using OMS.WMS.CaseManagement.Service.Models.Output;

namespace OMS.WMS.CaseManagement.Api.Controllers
{
    //[Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class AddOnsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AddOnsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("GetAllCaseCategories")]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(CrmCaseCategoryOutputModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetCrmCaseCategories()
        {
            var data = await _mediator.Send(new GetCrmCaseCategoryQuery());
            return StatusCode(data.ResponseCode, data);
        }

        [HttpGet("GetAllCasePriority")]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(CrmCasePriorityOutputModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllCasePriority()
        {
            var data = await _mediator.Send(new GetCrmCasePriorityQuery());
            return StatusCode(data.ResponseCode, data);
        }

        [HttpGet("GetAllCaseType")]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(CrmCaseTypeOutputModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllCaseType()
        {
            var data = await _mediator.Send(new GetCrmCaseTypeQuery());
            return StatusCode(data.ResponseCode, data);
        }

        [HttpGet("GetAllCaseProblemType")]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(CrmCaseProblemTypeOutputModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllCaseProblemType()
        {
            var data = await _mediator.Send(new GetCrmCaseProblemTypeQuery());
            return StatusCode(data.ResponseCode, data);
        }

        [HttpGet("GetAllCaseProblemReason")]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(CrmCaseProblemReasonOutputModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllCaseProblemReason()
        {
            var data = await _mediator.Send(new GetCrmCaseProblemReasonQuery());
            return StatusCode(data.ResponseCode, data);
        }

        [HttpGet("GetAllCaseResolutionType")]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(CrmCaseResolutionTypeOutputModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllCaseResolutionTypes()
        {
            var data = await _mediator.Send(new GetCrmCaseResolutionTypeQuery());
            return StatusCode(data.ResponseCode, data);
        }

        [HttpGet("GetAllCaseRequestType")]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(CrmCaseRequestTypeOutputModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllCaseRequestType()
        {
            var data = await _mediator.Send(new GetCrmCaseRequestTypeQuery());
            return StatusCode(data.ResponseCode, data);
        }

        [HttpGet("GetAllJobCardType")]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(JobCardTypeOutputModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllJobCardType() 
        {
            var data = await _mediator.Send(new GetJobCardTypesQuery());
            return StatusCode(data.ResponseCode, data);
        }

        [HttpGet, Route("GetServiceTypes")]
        public async Task<IActionResult> GetServiceTypes()
        {
            var response = await _mediator.Send(new GetCrmCaseServiceTypeQuery());
            return StatusCode(response.ResponseCode, response);
        }

        [HttpGet("GetAllCaseStatuses")]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(CrmCaseStatusOutputModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetCrmCaseStatuses()
        {
            var data = await _mediator.Send(new GetCrmCaseStatusesQuery());
            return StatusCode(data.ResponseCode, data);
        }

        [HttpGet("GetAllJobCardStatuses")]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(CrmCaseStatusOutputModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllJobCardStatuses()
        {
            var data = await _mediator.Send(new GetJobCardStatusQuery());
            return StatusCode(data.ResponseCode, data);
        }
    }
}
