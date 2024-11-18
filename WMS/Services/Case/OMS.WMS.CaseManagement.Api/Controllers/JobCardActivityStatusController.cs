using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.CaseManagement.Service.Infrastructure.Queries.JobCardActivityStatus;

namespace OMS.WMS.CaseManagement.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class JobCardActivityStatusController : ControllerBase
    {
        private readonly IMediator _mediator;

        public JobCardActivityStatusController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet, Route("GetAllActive")]
        [Produces("application/json")]
        public async Task<IActionResult> GetAllActive()
        {
            var response = await _mediator.Send(new GetAllActiveJobCardActivityStatusQuery());
            return StatusCode(response.ResponseCode, response);
        }

        [HttpGet, Route("GetAll")]
        [Produces("application/json")]
        public async Task<IActionResult> GetAll()
        {
            var response = await _mediator.Send(new GetAllJobCardActivityStatusQuery());
            return StatusCode(response.ResponseCode, response);
        }

        [HttpGet, Route("GetById/{Id}")]
        [Produces("application/json")]
        public async Task<IActionResult> GetById(int Id)
        {
            var response = await _mediator.Send(new GetJobCardActivityStatusByIdQuery(Id));
            return StatusCode(response.ResponseCode, response);
        }
    }
}
