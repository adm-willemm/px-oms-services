using MediatR;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.Person.Data.Requests;
using OMS.WMS.Person.Service.Commands;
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
        public async Task<IActionResult> GetPersonById(Guid id)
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

        [HttpPost, Route("AddPersonToCompany")]
        public async Task<IActionResult> AddPersonToCompany(Guid personId, Guid companyId)
        {
            var response = await _mediator.Send(new AddPersonToCompanyQuery(personId, companyId));
            return StatusCode(response.ResponseCode, response);
        }

        [HttpGet, Route("GetContactTypes")]
        public async Task<IActionResult> GetContactType()
        {
            var response = await _mediator.Send(new GetContactTypeQuery());
            return StatusCode(response.ResponseCode, response);
        }

        [Produces("application/json")]
        [HttpPost, Route("CreateContactDetail")]
        public async Task<IActionResult> CreateContactDetail(BuildingBlocks.Domain.Models.ContactDetailDto model)
        {
            var response = await _mediator.Send(new CreateContactDetailQuery(model));
            return StatusCode(response.ResponseCode, response);
        }

        [Produces("application/json")]
        [HttpPatch, Route("UpdateContactDetail")]
        public async Task<IActionResult> UpdateContactDetail(BuildingBlocks.Domain.Models.ContactDetailDto model)
        {
            var response = await _mediator.Send(new UpdateContactDetailQuery(model));
            return StatusCode(response.ResponseCode, response);
        }

        [Produces("application/json")]
        [HttpGet, Route("GetContactDetailById/{id}")]
        public async Task<IActionResult> GetContactDetailById(Guid id)
        {
            var response = await _mediator.Send(new GetContactDetailByIdQuery(id));
            return StatusCode(response.ResponseCode, response);
        }

        [Produces("application/json")]
        [HttpGet, Route("GetContactsDetailsByCompanyId/{id}")]
        public async Task<IActionResult> GetContactsDetailsByCompanyIdQuery(Guid id)
        {
            var response = await _mediator.Send(new GetContactsDetailsByCompanyIdQuery(id));
            return StatusCode(response.ResponseCode, response);
        }

        [HttpGet, Route("GetContactDetailTypes")]
        public async Task<IActionResult> GetContactDetailTypes()
        {
            var response = await _mediator.Send(new GetContactDetailTypesQuery());
            return StatusCode(response.ResponseCode, response);
        }

        [HttpPost, Route("GetContactDetails")]
        public async Task<IActionResult> GetContactDetails([FromBody] GetContactDetailsRequest request, CancellationToken token = default)
        {
            var response = await _mediator.Send(new GetAllContactsDetailsQuery(request.Pagination, request.Filter), token);
            return StatusCode(response.ResponseCode, response);
        }

        [HttpGet, Route("GetPersonAuditByIdAndVersionId/{id}/versionId/{versionId}")]
        public async Task<IActionResult> GetPersonAuditByIdAndVersionId(Guid id, int versionId)
        {
            var response = await _mediator.Send(new GetPersonAuditByIdAndVersionIdQuery(id, versionId));
            return StatusCode(response.ResponseCode, response);
        }

        [HttpGet, Route("GetContactDetailAuditByIdAndVersionId/{id}/versionId/{versionId}")]
        public async Task<IActionResult> GetContactDetailAuditByIdAndVersionId(Guid id, int versionId)
        {
            var response = await _mediator.Send(new GetContactDetailAuditByIdAndVersionIdQuery(id, versionId));
            return StatusCode(response.ResponseCode, response);
        }

        [HttpPost, Route("GetContactDetailsPersons")]
        public async Task<IActionResult> GetContactDetailsPersons([FromBody] GetContactDetailsRequest request, CancellationToken token = default)
        {
            var response = await _mediator.Send(new GetAllContactsDetailsPersonsQuery(request.Pagination, request.Filter), token);
            return StatusCode(response.ResponseCode, response);
        }

        [HttpGet, Route("GetAllDrivers")]
        public async Task<IActionResult> GetAllDrivers()
        {
            var response = await _mediator.Send(new GetAllDriversQuery());
            return StatusCode(response.ResponseCode, response);
        }

        [HttpGet, Route("GetAllActiveDrivers")]
        public async Task<IActionResult> GetAllActiveDrivers()
        {
            var response = await _mediator.Send(new GetAllActiveDriversQuery());
            return StatusCode(response.ResponseCode, response);
        }

        [HttpDelete, Route("SoftDeletePerson/{personId}/modifiedById/{modifiedById}")]
        public async Task<IActionResult> SoftDeletePerson(Guid personId, Guid modifiedById)
        {
            var response = await _mediator.Send(new SoftDeletePersonCommand(personId, modifiedById));
            return StatusCode(response.ResponseCode, response);
        }
    }
}
