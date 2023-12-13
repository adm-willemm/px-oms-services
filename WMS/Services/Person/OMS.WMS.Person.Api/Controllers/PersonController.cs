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

        [Produces("application/json")]
        [HttpPost, Route("CreatePerson")]
        public async Task<IActionResult> CreatePerson(BuildingBlocks.Domain.Models.PersonDto model)
        {
            var response = await _mediator.Send(new CreatePersonQuery(model));
            return StatusCode(response.ResponseCode, response);
        }

        [Produces("application/json")]
        [HttpPatch, Route("UpdatePerson")]
        public async Task<IActionResult> UpdatePerson(BuildingBlocks.Domain.Models.PersonDto model)
        {
            var response = await _mediator.Send(new UpdatePersonQuery(model));
            return StatusCode(response.ResponseCode, response);
        }

        [Produces("application/json")]
        [HttpDelete, Route("DeletePerson/{personId}")]
        public async Task<IActionResult> DeletePerson(Guid personId)
        {
            var response = await _mediator.Send(new DeletePersonQuery(personId));
            return StatusCode(response.ResponseCode, response);
        }

        [HttpGet, Route("GetDesignation")]
        public async Task<IActionResult> GetDesignation()
        {
            var response = await _mediator.Send(new GetDesignationQuery());
            return StatusCode(response.ResponseCode, response);
        }

        [HttpGet, Route("GetGender")]
        public async Task<IActionResult> GetGender()
        {
            var response = await _mediator.Send(new GetGenderQuery());
            return StatusCode(response.ResponseCode, response);
        }

        [HttpGet, Route("GetTitle")]
        public async Task<IActionResult> GetTitle()
        {
            var response = await _mediator.Send(new GetTitleQuery());
            return StatusCode(response.ResponseCode, response);
        }

        [HttpGet, Route("GetPersonsByCompany/{companyId}")]
        public async Task<IActionResult> GetPersonsByCompany(Guid companyId)
        {
            var response = await _mediator.Send(new GetPersonsByCompanyQuery(companyId));
            return StatusCode(response.ResponseCode, response);
        }

        [HttpGet, Route("GetPersonsByCompanyContact/{companyId}")]
        public async Task<IActionResult> GetPersonsByCompanyContact(Guid companyId)
        {
            var response = await _mediator.Send(new GetPersonsByCompanyContactQuery(companyId));
            return StatusCode(response.ResponseCode, response);
        }

        //[HttpGet, Route("GetContactType")]
        //public async Task<IActionResult> GetContactType()
        //{
        //    var response = await _mediator.Send(new GetContactTypesQuery());
        //    return StatusCode(response.ResponseCode, response);
        //}
    }
}
