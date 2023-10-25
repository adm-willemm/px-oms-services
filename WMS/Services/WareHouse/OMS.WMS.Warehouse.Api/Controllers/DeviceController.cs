using BuildingBlocks.Domain.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;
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
    public async Task<IActionResult> GetDevicesByCompanyId([FromQuery]PaginationModel paginationModel,Guid companyId)
    {
        var response = await _mediator.Send(new GetDeviceByCompanyIdQuery(paginationModel, companyId));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateDevice")]
    public async Task<IActionResult> UpdateDevice(DeviceDto deviceDto)
    {
        var response = await _mediator.Send(new UpdateDeviceCommand(deviceDto));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")] 
    [HttpPost, Route("CreateCompanyDevice")]
    public async Task<IActionResult> CreateCompanyDevice(DeviceDto deviceDto)
    {
        var response = await _mediator.Send(new CreateCompanyDeviceCommand(deviceDto));
        return StatusCode(response.ResponseCode, response);
    }
}
