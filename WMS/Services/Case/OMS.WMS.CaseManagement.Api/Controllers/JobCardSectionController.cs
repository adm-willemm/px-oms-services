using MapsterMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.CaseManagement.Service.Infrastructure.Queries.JobCardSection.Queries;

namespace OMS.WMS.CaseManagement.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class JobCardSectionController : ControllerBase
    {
        private readonly IMediator _mediator;
        public JobCardSectionController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet, Route("GetAllActive")]
        [Produces("application/json")]
        public async Task<IActionResult> GetAllActive()
        {
            var response = await _mediator.Send(new GetAllActiveJobCardSectionsQuery());
            return StatusCode(response.ResponseCode, response);
        }

        [HttpGet, Route("GetById/{Id}")]
        [Produces("application/json")]
        public async Task<IActionResult> GetById(int Id)
        {
            var response = await _mediator.Send(new GetJobCardSectionByIdQuery(Id));
            return StatusCode(response.ResponseCode, response);
        }

        [HttpGet, Route("GetAll")]
        [Produces("application/json")]
        public async Task<IActionResult> GetAll()
        {
            var response = await _mediator.Send(new GetAllJobCardSectionsQuery());
            return StatusCode(response.ResponseCode, response);
        }
    }
}
