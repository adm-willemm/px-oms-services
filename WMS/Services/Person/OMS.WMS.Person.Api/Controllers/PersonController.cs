using MediatR;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.Person.Data.Requests;
using OMS.WMS.Person.Service.Query;

namespace OMS.WMS.Person.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PersonController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IConfiguration _configuration;
        public PersonController(
                    IMediator mediator,
                    IConfiguration configuration)
        {
            _mediator = mediator;
            _configuration = configuration;
        }

        [HttpPost, Route("GetPersons")]
        public async Task<IActionResult> GetPersons([FromBody] GetPersonsRequest request, CancellationToken token = default)
        {
            var response = await _mediator.Send(new GetAllPersonsQuery(request.Pagination, request.Filter), token);
            return StatusCode(response.ResponseCode, response);
        }

        [HttpGet, Route("GetPersonById/{id}")]
        public async Task<IActionResult> GetCompanyById(Guid id)
        {
            var response = await _mediator.Send(new GetPersonByIdQuery(id));
            return StatusCode(response.ResponseCode, response);
        }
    }
}
