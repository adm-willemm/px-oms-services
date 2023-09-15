using Microsoft.AspNetCore.Mvc;
using OMS.WMS.Retailer.Data.Requests.Address;
using OMS.WMS.Retailer.Data.Requests.Contact;
using OMS.WMS.Retailer.Service.Command.Address;
using OMS.WMS.Retailer.Service.Command.Contacts;
using OMS.WMS.Retailer.Service.Query.CompanyUtilities;
using OMS.WMS.Retailer.Service.Query.Contacts;
using OMS.WMS.Retailer.Service.Query.General;

namespace OMS.WMS.Retailer.Api.Controllers;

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
    [HttpPost, Route("CreateAddress")]
    public async Task<IActionResult> CreateAddress(CreateAddressRequest createAddressRequest)
    {
        var response = await _mediator.Send(new CreateAddressCommand(createAddressRequest));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateAddress/{addressId}")]
    public async Task<IActionResult> UpdateAddress(UpdateAddressRequest updateAddressRequest, Guid addressId)
    {
        var response = await _mediator.Send(new UpdateAddressCommand(updateAddressRequest, addressId));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [Produces("application/json")]
    [HttpPost, Route("CreatePerson/{companyId}")]
    public async Task<IActionResult> CreatePerson(CreatePersonRequest createPersonRequest, Guid companyId)
    {
        var response = await _mediator.Send(new CreatePersonCommand(createPersonRequest, companyId));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdatePerson/{personId}")]
    public async Task<IActionResult> UpdatePerson(UpdatePersonRequest updatePersonRequest, Guid personId)
    {
        var response = await _mediator.Send(new UpdatePersonCommand(updatePersonRequest, personId));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [Produces("application/json")]
    [HttpDelete, Route("DeletePerson/{companyId}/{personId}")]
    public async Task<IActionResult> DeletePerson(Guid personId, Guid companyId)
    {
        var response = await _mediator.Send(new DeletePersonCommand(personId, companyId));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [Produces("application/json")]
    [HttpDelete, Route("DeleteAddress/{addressId}")]
    public async Task<IActionResult> DeleteAddress(Guid addressId)
    {
        var response = await _mediator.Send(new DeleteAddressCommand(addressId));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [Produces("application/json")]
    [HttpGet, Route("GetSinglePersonById/{personId}")]
    public async Task<IActionResult> GetSinglePersonById(Guid personId)
    {
        var response = await _mediator.Send(new GetSinglePersonByIdQuery(personId));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [Produces("application/json")]
    [HttpGet, Route("GetAllPersonsByCompanyId/{companyId}")]
    public async Task<IActionResult> GetAllPersonsByCompanyId(Guid companyId, int page, int pageSize)
    {
        var response = await _mediator.Send(new GetAllPersonsByCompanyIdQuery(companyId, page, pageSize));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [Produces("application/json")]
    [HttpGet, Route("GetAddressById/{addressId}")]
    public async Task<IActionResult> GetAddressById(Guid addressId)
    {
        var response = await _mediator.Send(new GetAddressByIdQuery(addressId));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [Produces("application/json")]
    [HttpGet, Route("GetAllAddresses")]
    public async Task<IActionResult> GetAllAddresses(int page = 1, int pageSize = 20)
    {
        var response = await _mediator.Send(new GetAllAddressesQuery(page, pageSize));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [Produces("application/json")]
    [HttpGet, Route("GetRegions")]
    public async Task<IActionResult> GetRegions()
    {
        var response = await _mediator.Send(new GetRegionsQuery());
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [Produces("application/json")]
    [HttpGet, Route("GetAddressTypes")]
    public async Task<IActionResult> GetAddressTypes()
    {
        var response = await _mediator.Send(new GetAddressTypesQuery());
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [Produces("application/json")]
    [HttpGet, Route("GetDesignation")]
    public async Task<IActionResult> GetDesignation()
    {
        var response = await _mediator.Send(new GetDesignationQuery());
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [Produces("application/json")]
    [HttpGet, Route("GetGender")]
    public async Task<IActionResult> GetGender()
    {
        var response = await _mediator.Send(new GetGenderQuery());
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [Produces("application/json")]
    [HttpGet, Route("GetTitle")]
    public async Task<IActionResult> GetTitle()
    {
        var response = await _mediator.Send(new GetTitleQuery());
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [Produces("application/json")]
    [HttpGet, Route("GetContactType")]
    public async Task<IActionResult> GetContactType()
    {
        var response = await _mediator.Send(new GetContactTypesQuery());
        return StatusCode(response.ResponseCode, response.ResponseData);
    }
}