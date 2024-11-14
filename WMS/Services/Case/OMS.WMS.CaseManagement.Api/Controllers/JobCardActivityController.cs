using BuildingBlocks.Domain.Models;
using OMS.WMS.CaseManagement.Service.Infrastructure.Queries.DailyStartEndTime;
using OMS.WMS.CaseManagement.Service.Infrastructure.Queries.JobCardActivity;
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
    }
}
