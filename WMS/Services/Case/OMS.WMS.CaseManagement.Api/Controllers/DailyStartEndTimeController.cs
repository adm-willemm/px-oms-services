using BuildingBlocks.Domain.Models;
using OMS.WMS.CaseManagement.Service.Infrastructure.Commands.DailyStartEndTime;
using OMS.WMS.CaseManagement.Service.Infrastructure.Queries.DailyStartEndTime;
using OMS.WMS.CaseManagement.Service.Models.Input;
using OMS.WMS.CaseManagement.Service.Models.Output;
using OMS.WMS.Company.Service.Query.Company;

namespace OMS.WMS.CaseManagement.Api.Controllers
{
    //[Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class DailyStartEndTimeController : ControllerBase
    {
        private readonly IMediator _mediator;

        public DailyStartEndTimeController(IMediator mediator)
        {
            _mediator = mediator;
        }


        [HttpPost, Route("GetDailyStartEndTimes")]
        public async Task<IActionResult> GetDailyStartEndTimes([FromBody] GetDailyStartEndTimesRequest request, CancellationToken token = default)
        {
            var response = await _mediator.Send(new GetDailyStartEndTimesQuery(request.Pagination, request.Filter), token);
            return StatusCode(response.ResponseCode, response);
        }

        /// <summary>
        /// Creates Daily Start End Time details.
        /// </summary>
        /// <param name="request">The request body containing DailyStartEndTime details.</param>
        /// <returns>The result of DailyStartEndTime creation.</returns>
        [HttpPost("CreateDailyStartEndTime")]        
        public async Task<IActionResult> CreateDailyStartEndTime([FromBody] DailyStartEndTimeDto request)
        {
            var data = await _mediator.Send(new AddDailyStartEndTimeCommand(request));
            return StatusCode(data.ResponseCode, data);
        }

        /// <summary>
        /// Update DailyStartEndTime details. 
        /// </summary>
        /// <param name="request">The request body containing Daily Start End Time details.</param>
        /// <returns>The result of DailyStartEndTime creation.</returns>
        [HttpPut("UpdateDailyStartEndTime")]        
        public async Task<IActionResult> UpdateDailyStartEndTime([FromBody] DailyStartEndTimeDto request)
        {
            var data = await _mediator.Send(new UpdateDailyStartEndTimeCommand(request));
            return StatusCode(data.ResponseCode, data);
        }

        /// <summary>
        /// Get a CRM DailyStartEndTime by its ID.
        /// </summary>
        /// <param name="Id">The ID of the Daily Start End Time.</param>
        /// <returns>The CRM DailyStartEndTime.</returns>
        [HttpGet("GetDailyStartEndTimeById/{id}")]        
        public async Task<IActionResult> GetCrmDailyStartEndTimeById(Guid id)
        {
            var data = await _mediator.Send(new GetDailyStartEndTimeByIdQuery(id));
            return StatusCode(data.ResponseCode, data);
        }

        /// <summary>
        /// Delete CRM Daily Start End Time by its ID.
        /// </summary>
        /// <param name="Id">The ID of the Daily Start End Time.</param>
        /// <returns>The Result True/False.</returns>
        [HttpDelete("DeleteDailyStartEndTime/{id}")]
        public async Task<IActionResult> DeleteDailyStartEndTime(Guid id)
        {
            var data = await _mediator.Send(new DeleteDailyStartEndTimeCommand(id));
            return StatusCode(data.ResponseCode, data);
        }
    }
}
