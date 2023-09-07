using MediatR;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.WareHouse.Service.Query.VehicleTypes;
using OMS.WMS.WareHouse.Service.Query.WarehouseTypes;

namespace OMS.WMS.Warehouse.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UtilityController : ControllerBase
{
    private readonly IMediator _mediator;
    public UtilityController(IMediator mediator) => _mediator = mediator;

    [Produces("application/json")]
    [HttpGet, Route("GetVehicleType")]
    public async Task<IActionResult> GetVehicleType()
    {
        var response = await _mediator.Send(new GetVehicleTypesQuery());
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [Produces("application/json")]
    [HttpGet, Route("GetVehicleTypeById/{vehicleType}")]
    public async Task<IActionResult> GetVehicleTypeById(int vehicleType = 1)
    {
        var response = await _mediator.Send(new GetVehicleTypeByIdQuery(vehicleType));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [Produces("application/json")]
    [HttpGet, Route("GetWarehouseType")]
    public async Task<IActionResult> GetWarehouseType()
    {
        var response = await _mediator.Send(new GetWarehouseTypesQuery());
        return StatusCode(response.ResponseCode, response.ResponseData);
    }
}
