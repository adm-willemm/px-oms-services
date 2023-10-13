using Microsoft.AspNetCore.Mvc;
using OMS.WMS.Company.Data.Requests.Address;
using OMS.WMS.Company.Data.Requests.Contact;
using OMS.WMS.Company.Service.Command.Address;
using OMS.WMS.Company.Service.Command.Contacts;
using OMS.WMS.Company.Service.Query.Contacts;

namespace OMS.WMS.Company.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AddressController : ControllerBase
{
    private readonly IMediator _mediator;
    public AddressController(IMediator mediator) => _mediator = mediator;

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
    [HttpDelete, Route("DeleteAddress/{addressId}")]
    public async Task<IActionResult> DeleteAddress(Guid addressId)
    {
        var response = await _mediator.Send(new DeleteAddressCommand(addressId));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [HttpGet, Route("GetAddressById/{addressId}")]
    public async Task<IActionResult> GetAddressById(Guid addressId)
    {
        var response = await _mediator.Send(new GetAddressByIdQuery(addressId));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [HttpGet, Route("GetAllAddresses")]
    public async Task<IActionResult> GetAllAddresses(int page = 1, int pageSize = 20)
    {
        var response = await _mediator.Send(new GetAllAddressesQuery(page, pageSize));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [HttpGet, Route("GetAddressTypes")]
    public async Task<IActionResult> GetAddressTypes()
    {
        var response = await _mediator.Send(new GetAddressTypesQuery());
        return StatusCode(response.ResponseCode, response.ResponseData);
    }
}
