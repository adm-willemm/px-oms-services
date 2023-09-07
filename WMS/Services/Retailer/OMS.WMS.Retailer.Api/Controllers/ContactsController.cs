using BuildingBlocks.Domain.Models.Response;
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
    [HttpPost, Route("CreatePerson/{companyId}")]
    public async Task<IActionResult> CreatePerson(CreatePersonRequest createPersonRequest, Guid companyId)
    {
        var response = await _mediator.Send(new CreatePersonCommand(createPersonRequest, companyId));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [Produces("application/json")]
    [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status200OK)]
    [HttpGet, Route("GetSinglePersonById/{personId}")]
    public async Task<IActionResult> GetSinglePersonById(Guid personId)
    {
        var response = await _mediator.Send(new GetSinglePersonByIdQuery(personId));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [Produces("application/json")]
    [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status200OK)]
    [HttpGet, Route("GetAllPersonsByCompanyId/{companyId}")]
    public async Task<IActionResult> GetAllPersonsByCompanyId(Guid companyId)
    {
        var response = await _mediator.Send(new GetAllPersonsByCompanyIdQuery(companyId));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [Produces("application/json")]
    [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status200OK)]
    [HttpGet, Route("GetAddressById/{addressId}")]
    public async Task<IActionResult> GetAddressById(Guid addressId)
    {
        var response = await _mediator.Send(new GetAddressByIdQuery(addressId));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [Produces("application/json")]
    [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status200OK)]
    [HttpGet, Route("GetAllAddresses")]
    public async Task<IActionResult> GetAllAddresses()
    {
        var response = await _mediator.Send(new GetAllAddressesQuery());
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [Produces("application/json")]
    [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status200OK)]
    [HttpGet, Route("GetRegions")]
    public async Task<IActionResult> GetRegions()
    {
        var response = await _mediator.Send(new GetRegionsQuery());
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [Produces("application/json")]
    [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status200OK)]
    [HttpGet, Route("GetAddressTypes")]
    public async Task<IActionResult> GetAddressTypes()
    {
        var response = await _mediator.Send(new GetAddressTypesQuery());
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [Produces("application/json")]
    [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status200OK)]
    [HttpGet, Route("GetDesignation")]
    public async Task<IActionResult> GetDesignation()
    {
        var response = await _mediator.Send(new GetDesignationQuery());
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [Produces("application/json")]
    [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status200OK)]
    [HttpGet, Route("GetGender")]
    public async Task<IActionResult> GetGender()
    {
        var response = await _mediator.Send(new GetGenderQuery());
        return StatusCode(response.ResponseCode, response.ResponseData);
    }
                                                                                
    [Produces("application/json")]
    [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status200OK)]
    [HttpGet, Route("GetTitle")]
    public async Task<IActionResult> GetTitle()
    {
        var response = await _mediator.Send(new GetTitleQuery());
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [Produces("application/json")]
    [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status200OK)]
    [HttpGet, Route("GetContactType")]
    public async Task<IActionResult> GetContactType()
    {
        var response = await _mediator.Send(new GetContactTypesQuery());
        return StatusCode(response.ResponseCode, response.ResponseData);
    }
}