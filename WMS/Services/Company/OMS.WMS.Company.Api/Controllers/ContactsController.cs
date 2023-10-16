using Microsoft.AspNetCore.Mvc;
using OMS.WMS.Company.Data.Requests.Contact;
using OMS.WMS.Company.Service.Command.Contacts;
using OMS.WMS.Company.Service.Query.CompanyUtilities;
using OMS.WMS.Company.Service.Query.Contacts;

namespace OMS.WMS.Company.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ContactsController : ControllerBase
{
    private readonly IMediator _mediator;
    public ContactsController(IMediator mediator)
    {
        _mediator = mediator;
    }   

    [Produces("application/json")]
    [HttpPost, Route("CreatePerson/{companyId}")]
    public async Task<IActionResult> CreatePerson(CreatePersonRequest createPersonRequest, Guid companyId)
    {
        var response = await _mediator.Send(new CreatePersonCommand(createPersonRequest, companyId));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdatePerson/{personId}")]
    public async Task<IActionResult> UpdatePerson(UpdatePersonRequest updatePersonRequest, Guid personId)
    {
        var response = await _mediator.Send(new UpdatePersonCommand(updatePersonRequest, personId));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpDelete, Route("DeletePerson/{companyId}/{personId}")]
    public async Task<IActionResult> DeletePerson(Guid personId, Guid companyId)
    {
        var response = await _mediator.Send(new DeletePersonCommand(personId, companyId));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetSinglePersonById/{personId}")]
    public async Task<IActionResult> GetSinglePersonById(Guid personId)
    {
        var response = await _mediator.Send(new GetSinglePersonByIdQuery(personId));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetAllPersonsByCompanyId/{companyId}")]
    public async Task<IActionResult> GetAllPersonsByCompanyId(Guid companyId, int page, int pageSize)
    {
        var response = await _mediator.Send(new GetAllPersonsByCompanyIdQuery(companyId, page, pageSize));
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

    [HttpGet, Route("GetContactType")]
    public async Task<IActionResult> GetContactType()
    {
        var response = await _mediator.Send(new GetContactTypesQuery());
        return StatusCode(response.ResponseCode, response);
    }
}