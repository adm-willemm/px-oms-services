using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.WareHouse.Service.Commands;
using OMS.WMS.WareHouse.Service.Commands.Device;
using OMS.WMS.WareHouse.Service.Query.Device;
using Swashbuckle.AspNetCore.Annotations;

namespace OMS.WMS.Warehouse.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class DeviceController : ControllerBase
{
    private readonly IMediator _mediator;
    public DeviceController(IMediator mediator) => _mediator = mediator;

    [Produces("application/json")]
    [SwaggerResponse(202, type: typeof(OMSResponse))]
    [SwaggerResponse(404, type: typeof(OMSResponse))]
    [HttpGet, Route("GetDevicesByCompanyId/{companyId}")]
    public async Task<IActionResult> GetDevicesByCompanyId([FromQuery]PaginationModel paginationModel,Guid companyId)
    {
        var response = await _mediator.Send(new GetDeviceByCompanyIdQuery(paginationModel, companyId));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [SwaggerResponse(200, type: typeof(OMSResponse))]
    [SwaggerResponse(404, type: typeof(OMSResponse))]
    [SwaggerResponse(500, type: typeof(OMSResponse))]
    [HttpPatch, Route("UpdateDevice")]
    public async Task<IActionResult> UpdateDevice(DeviceDto deviceDto)
    {
        var response = await _mediator.Send(new UpdateDeviceCommand(deviceDto));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [SwaggerResponse(201, type: typeof(OMSResponse))]
    [SwaggerResponse(404, type: typeof(OMSResponse))]
    [SwaggerResponse(500, type: typeof(OMSResponse))]
    [HttpPost, Route("CreateCompanyDevice")]
    public async Task<IActionResult> CreateCompanyDevice(DeviceDto deviceDto)
    {
        var response = await _mediator.Send(new CreateCompanyDeviceCommand(deviceDto));
        return StatusCode(response.ResponseCode, response);
    }
}
