using BuildingBlocks.Domain.Models;
using OMS.WMS.CaseManagement.Service.Infrastructure.Commands.DailyStartEndTime;
using OMS.WMS.CaseManagement.Service.Infrastructure.Commands.JobCardActivityResponse;
using OMS.WMS.CaseManagement.Service.Infrastructure.Queries.DailyStartEndTime;
using OMS.WMS.CaseManagement.Service.Infrastructure.Queries.JobCardActivity;
using OMS.WMS.CaseManagement.Service.Infrastructure.Queries.JobCardActivityItemResponse;
using OMS.WMS.CaseManagement.Service.Models.Input;
using OMS.WMS.CaseManagement.Service.Models.Output;
using OMS.WMS.Company.Service.Query.Company;

namespace OMS.WMS.CaseManagement.Api.Controllers
{
    //[Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class JobCardActivityController : ControllerBase
    {
        private readonly IMediator _mediator;

        public JobCardActivityController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Get a Job Card Activity By Job Card Type Id.
        /// </summary>
        /// <param name="Id">The ID of Job Card Type.</param>
        /// <returns>The Job Card Activity, with items and sections.</returns>
        [HttpGet("GetJobCardActivityByJobCardTypeId/{id}")]
        public async Task<IActionResult> GetJobCardActivityByJobCardTypeId(int id)
        {
            var data = await _mediator.Send(new GetJobCardActivityByJobCardTypeIdQuery(id));
            return StatusCode(data.ResponseCode, data);
        }

        /// <summary>
        /// Creates Job Card Activity Response with response items details.
        /// </summary>
        /// <param name="request">The request body containing Job Card Activity Response with response items details.</param>
        /// <returns>The result of Job Card Activity Response creation.</returns>
        [HttpPost("CreateJobCardActivityResponses")]
        public async Task<IActionResult> CreateJobCardActivityResponses([FromBody] JobCardActivityResponseInputModel request)
        {
            var data = await _mediator.Send(new AddJobCardActivityResponseCommand(request));
            return StatusCode(data.ResponseCode, data);
        }

        /// <summary>
        /// Update Job Card Activity Response with response items details. 
        /// </summary>
        /// <param name="request">The request body containing Job Card Activity Response with response items details.</param>
        /// <returns>The result of Job Card Activity Response update.</returns>
        [HttpPut("UpdateJobCardActivityResponses")]
        public async Task<IActionResult> UpdateJobCardActivityResponses([FromBody] JobCardActivityResponseInputModel request)
        {
            var data = await _mediator.Send(new UpdateJobCardActivityResponseCommand(request));
            return StatusCode(data.ResponseCode, data);
        }

        /// <summary>
        /// Get a Job Card Activity Item Responses By Job Card Id.
        /// </summary>
        /// <param name="Id">The ID of Job Card.</param>
        /// <returns>The Job Card Activity Item Responses.</returns>
        [HttpGet("GetJobCardActivityItemResponsesByJobCardId/{id}")]
        public async Task<IActionResult> GetJobCardActivityItemResponsesByJobCardId(Guid id)
        {
            var data = await _mediator.Send(new GetJobCardActivityItemResponsesByJobCardIdQuery(id));
            return StatusCode(data.ResponseCode, data);
        }
    }
}
