using MediatR;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.Warehouse.Data.Models.Requests.Devices;
using OMS.WMS.WareHouse.Service.Commands;
using OMS.WMS.WareHouse.Service.Commands.Device;
using OMS.WMS.WareHouse.Service.Query.Device;

namespace OMS.WMS.Warehouse.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class DeviceController : ControllerBase
{
    private readonly IMediator _mediator;
    public DeviceController(IMediator mediator) => _mediator = mediator;

    [Produces("application/json")]
    [HttpGet, Route("GetDevicesByCompanyId/{companyId}")]
    public async Task<IActionResult> GetDevicesByCompanyId(Guid companyId)
    {
        var response = await _mediator.Send(new GetDeviceByCompanyIdQuery(companyId));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateDeviceStatus/{companyId}")]
    public async Task<IActionResult> UpdateDeviceStatus(UpdateDeviceStatusRequest updateDeviceStatusRequest, Guid companyId)
    {
        var response = await _mediator.Send(new UpdateDeviceStatusCommand(updateDeviceStatusRequest, companyId));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateDevice/{deviceId}/{companyId}")]
    public async Task<IActionResult> UpdateDevice(UpdateDeviceRequest updateDeviceRequest, Guid deviceId, Guid companyId)
    {
        var response = await _mediator.Send(new UpdateDeviceCommand(updateDeviceRequest, deviceId, companyId));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [Produces("application/json")]
    [HttpPatch, Route("CreateCompanyDevice/{companyId}")]
    public async Task<IActionResult> CreateCompanyDevice(CreateDeviceRequest createDeviceRequest, Guid companyId)
    {
        var response = await _mediator.Send(new CreateCompanyDeviceCommand(createDeviceRequest, companyId));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }
}
