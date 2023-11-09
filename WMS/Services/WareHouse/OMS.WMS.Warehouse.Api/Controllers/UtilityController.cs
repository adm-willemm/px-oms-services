using BuildingBlocks.Domain.Models.Response;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.WareHouse.Service.Query.VehicleTypes;
using OMS.WMS.WareHouse.Service.Query.WarehouseTypes;
using Swashbuckle.AspNetCore.Annotations;

namespace OMS.WMS.Warehouse.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class UtilityController : ControllerBase
{
    private readonly IMediator _mediator;
    public UtilityController(IMediator mediator) => _mediator = mediator;

    [Produces("application/json")]
    [SwaggerResponse(200, type: typeof(OMSResponse))]
    [SwaggerResponse(404, type: typeof(OMSResponse))]
    [HttpGet, Route("GetVehicleType")]
    public async Task<IActionResult> GetVehicleType()
    {
        var response = await _mediator.Send(new GetVehicleTypesQuery());
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [SwaggerResponse(200, type: typeof(OMSResponse))]
    [SwaggerResponse(404, type: typeof(OMSResponse))]
    [HttpGet, Route("GetVehicleTypeById/{vehicleType}")]
    public async Task<IActionResult> GetVehicleTypeById(int vehicleType = 1)
    {
        var response = await _mediator.Send(new GetVehicleTypeByIdQuery(vehicleType));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [SwaggerResponse(200, type: typeof(OMSResponse))]
    [SwaggerResponse(404, type: typeof(OMSResponse))]
    [HttpGet, Route("GetWarehouseType")]
    public async Task<IActionResult> GetWarehouseType()
    {
        var response = await _mediator.Send(new GetWarehouseTypesQuery());
        return StatusCode(response.ResponseCode, response);
    }
}
