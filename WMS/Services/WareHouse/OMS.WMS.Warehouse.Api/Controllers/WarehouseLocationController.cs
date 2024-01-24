using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.Warehouse.Data.Models.Requests;
using OMS.WMS.WareHouse.Service.Commands.WarehouseLocations;
using OMS.WMS.WareHouse.Service.Query.WarehouseLocations;
using Swashbuckle.AspNetCore.Annotations;

namespace OMS.WMS.Warehouse.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class WarehouseLocationController : ControllerBase
{
    private readonly IMediator _mediator;
    public WarehouseLocationController(IMediator mediator) => _mediator = mediator;

    [Produces("application/json")]
    [SwaggerResponse(200, type: typeof(OMSResponse))]
    [SwaggerResponse(404, type: typeof(OMSResponse))]
    [SwaggerResponse(500, type: typeof(OMSResponse))]
    [HttpPatch, Route("UpdateWarehouseLocationStatus")]
    public async Task<IActionResult> UpdateWarehouseLocationStatus(WarehouseLocationDto warehouseLocationDto)
    {
        var response = await _mediator.Send(new UpdateWarehouseLocationStatusCommand(warehouseLocationDto));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [SwaggerResponse(200, type: typeof(OMSResponse))]
    [SwaggerResponse(404, type: typeof(OMSResponse))]
    [SwaggerResponse(500, type: typeof(OMSResponse))]
    [HttpDelete, Route("DeleteWareHouseLocation/{warehouseId}/{warehouseLocationId}")]
    public async Task<IActionResult> DeleteWareHouseLocation(Guid warehouseId, Guid warehouseLocationId)
    {
        var response = await _mediator.Send(new DeleteWareHouseLocationCommand(warehouseLocationId, warehouseId));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [SwaggerResponse(201, type: typeof(OMSResponse))]
    [SwaggerResponse(404, type: typeof(OMSResponse))]
    [SwaggerResponse(500, type: typeof(OMSResponse))]
    [HttpPost, Route("CreateWarehouseLocation")]
    public async Task<IActionResult> CreateWarehouseLocation(WarehouseLocationDto warehouseLocationDto)
    {
        var response = await _mediator.Send(new CreateWareHouseLocationCommand(warehouseLocationDto));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [SwaggerResponse(200, type: typeof(OMSResponse))]
    [SwaggerResponse(404, type: typeof(OMSResponse))]
    [HttpPost, Route("GetAllWarehouseLocations")]
    public async Task<IActionResult> GetAllWarehouseLocations([FromBody] GetWarehouseLocationsRequest request)
    {
        var response = await _mediator.Send(new GetAllWareHouseLocationsQuery(request.Pagination, request.Filter));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [SwaggerResponse(200, type: typeof(OMSResponse))]
    [SwaggerResponse(404, type: typeof(OMSResponse))]
    [HttpPost, Route("GetAllWarehouseLocationsByWarehouseId/{warehouseId}")]
    public async Task<IActionResult> GetAllWarehouseLocationsByWareHouseId([FromBody] PaginationModel paginationModel, Guid warehouseId)
    {
        var response = await _mediator.Send(new GetWareHouseLocationsByWareHouseIdQuery(paginationModel, warehouseId));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [SwaggerResponse(200, type: typeof(OMSResponse))]
    [SwaggerResponse(404, type: typeof(OMSResponse))]
    [SwaggerResponse(500, type: typeof(OMSResponse))]
    [HttpPatch, Route("UpdateWarehouseLocation")]
    public async Task<IActionResult> UpdateWarehouseLocation(WarehouseLocationDto warehouseLocationDto)
    {
        var response = await _mediator.Send(new UpdateWarehouseLocationCommand(warehouseLocationDto));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [SwaggerResponse(200, type: typeof(OMSResponse))]
    [SwaggerResponse(404, type: typeof(OMSResponse))]
    [SwaggerResponse(500, type: typeof(OMSResponse))]
    [HttpGet, Route("GetWarehouseLocationById/{id}")]
    public async Task<IActionResult> GetWarehouseLocationById(Guid id)
    {
        var response = await _mediator.Send(new GetWareHouseLocationByIdQuery(id));
        return StatusCode(response.ResponseCode, response);
    }
}