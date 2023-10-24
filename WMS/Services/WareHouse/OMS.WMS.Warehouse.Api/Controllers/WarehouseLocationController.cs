using BuildingBlocks.Domain.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.WareHouse.Service.Commands.WarehouseLocations;
using OMS.WMS.WareHouse.Service.Query.WarehouseLocations;

namespace OMS.WMS.Warehouse.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class WarehouseLocationController : ControllerBase
{
    private readonly IMediator _mediator;
    public WarehouseLocationController(IMediator mediator) => _mediator = mediator;

    [Produces("application/json")]
    [HttpPatch, Route("UpdateWarehouseLocationStatus")]
    public async Task<IActionResult> UpdateWarehouseLocationStatus(WarehouseLocationDto warehouseLocationDto)
    {
        var response = await _mediator.Send(new UpdateWarehouseLocationStatusCommand(warehouseLocationDto));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [Produces("application/json")]
    [HttpDelete, Route("DeleteWareHouseLocation/{warehouseId}/{warehouseLocationId}")]
    public async Task<IActionResult> DeleteWareHouseLocation(Guid warehouseId, Guid warehouseLocationId)
    {
        var response = await _mediator.Send(new DeleteWareHouseLocationCommand(warehouseLocationId, warehouseId));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [Produces("application/json")]
    [HttpPost, Route("CreateWarehouseLocation")]
    public async Task<IActionResult> CreateWarehouseLocation(WarehouseLocationDto warehouseLocationDto)
    {
        var response = await _mediator.Send(new CreateWareHouseLocationCommand(warehouseLocationDto));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [Produces("application/json")]
    [HttpGet, Route("GetAllWarehouseLocations")]
    public async Task<IActionResult> GetAllWarehouseLocations(int page = 1, int pageSize = 20)
    {
        var response = await _mediator.Send(new GetAllWareHouseLocationsQuery(page, pageSize));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [Produces("application/json")]
    [HttpGet, Route("GetAllWarehouseLocationsByWarehouseId/{warehouseId}")]
    public async Task<IActionResult> GetAllWarehouseLocationsByWareHouseId(Guid warehouseId, int page = 1, int pageSize = 20)
    {
        var response = await _mediator.Send(new GetWareHouseLocationsByWareHouseIdQuery(warehouseId, page, pageSize));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateWarehouseLocation")]
    public async Task<IActionResult> UpdateWarehouseLocation(WarehouseLocationDto warehouseLocationDto)
    {
        var response = await _mediator.Send(new UpdateWarehouseLocationCommand(warehouseLocationDto));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }
}
