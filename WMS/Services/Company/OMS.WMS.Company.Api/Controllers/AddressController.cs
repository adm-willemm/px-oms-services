using Microsoft.AspNetCore.Mvc;
using OMS.WMS.Company.Data.Requests;
using OMS.WMS.Company.Service.Command.Address;
using OMS.WMS.Company.Service.Command.Contacts;
using OMS.WMS.Company.Service.Query.BankDetail;
using OMS.WMS.Company.Service.Query.Company;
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
    public async Task<IActionResult> CreateAddress(BuildingBlocks.Domain.Models.AddressDto model)
    {
        var response = await _mediator.Send(new CreateAddressCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateAddress")]
    public async Task<IActionResult> UpdateAddress(BuildingBlocks.Domain.Models.AddressDto model)
    {
        var response = await _mediator.Send(new UpdateAddressCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpDelete, Route("DeleteAddress/{addressId}")]
    public async Task<IActionResult> DeleteAddress(Guid addressId)
    {
        var response = await _mediator.Send(new DeleteAddressCommand(addressId));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetAddressById/{addressId}")]
    public async Task<IActionResult> GetAddressById(Guid addressId)
    {
        var response = await _mediator.Send(new GetAddressByIdQuery(addressId));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetAllAddresses")]
    public async Task<IActionResult> GetAllAddresses(int page = 1, int pageSize = 20)
    {
        var response = await _mediator.Send(new GetAllAddressesQuery(page, pageSize));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetAddressTypes")]
    public async Task<IActionResult> GetAddressTypes()
    {
        var response = await _mediator.Send(new GetAddressTypesQuery());
        return StatusCode(response.ResponseCode, response);
    }

    [HttpPost, Route("GetAddresses")]
    public async Task<IActionResult> GetAddresses([FromBody] GetAddressesRequest request, CancellationToken token = default)
    {
        var response = await _mediator.Send(new GetAddressesQuery(request.Pagination, request.Filter), token);
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetAddressAuditByIdAndVersionId/{id}/versionId/{versionId}")]
    public async Task<IActionResult> GetAddressAuditByIdAndVersionId(Guid id, int versionId)
    {
        var response = await _mediator.Send(new GetAddressAuditByIdAndVersionIdQuery(id, versionId));
        return StatusCode(response.ResponseCode, response);
    }
}
