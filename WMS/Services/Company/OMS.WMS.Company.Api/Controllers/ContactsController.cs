using Microsoft.AspNetCore.Mvc;
using OMS.WMS.Company.Data.Requests;
using OMS.WMS.Company.Service.Command.Contacts;
using OMS.WMS.Company.Service.Query.BankDetail;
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
    [HttpPost, Route("CreatePerson")]
    public async Task<IActionResult> CreatePerson(BuildingBlocks.Domain.Models.PersonDto model)
    {
        var response = await _mediator.Send(new CreatePersonCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdatePerson")]
    public async Task<IActionResult> UpdatePerson(BuildingBlocks.Domain.Models.PersonDto model)
    {
        var response = await _mediator.Send(new UpdatePersonCommand(model));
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
    public async Task<IActionResult> GetAllPersonsByCompanyId(Guid companyId, int page = 1, int pageSize = 20)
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

    [HttpPost, Route("GetPersons")]
    public async Task<IActionResult> GetPersons([FromBody] GetPersonsRequest request, CancellationToken token = default)
    {
        var response = await _mediator.Send(new GetAllPersonsQuery(request.Pagination, request.Filter), token);
        return StatusCode(response.ResponseCode, response);
    }
}