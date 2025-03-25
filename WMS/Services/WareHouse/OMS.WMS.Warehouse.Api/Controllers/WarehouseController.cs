using BuildingBlocks.Domain.Filters;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.Warehouse.Data.Models.Requests;
using OMS.WMS.WareHouse.Service.Commands.Warehouses;
using OMS.WMS.WareHouse.Service.Query.Warehouses;
using Swashbuckle.AspNetCore.Annotations;

namespace OMS.WMS.Warehouse.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class WarehouseController : ControllerBase
{
    private readonly IMediator _mediator;
    public WarehouseController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost, Route("GetAllWarehouses")]
    public async Task<IActionResult> GetAllWarehouses([FromBody] GetWarehousesRequest request)
    {
        var response = await _mediator.Send(new GetAllWarehousesQuery(request.Pagination, request.Filter));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [SwaggerResponse(200, type: typeof(OMSResponse))]
    [SwaggerResponse(404, type: typeof(OMSResponse))]
    [HttpGet, Route("GetWarehouseById/{warehouseId}")]
    public async Task<IActionResult> GetWarehouseById(Guid warehouseId)
    {
        var response = await _mediator.Send(new GetWarehouseByIdQuery(warehouseId));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [SwaggerResponse(200, type: typeof(OMSResponse))]
    [SwaggerResponse(404, type: typeof(OMSResponse))]
    [HttpGet, Route("GetWarehousesByCompanyId/{companyId}")]
    public async Task<IActionResult> GetWarehousesByCompanyId([FromQuery] PaginationModel paginationModel, Guid companyId)
    {
        var response = await _mediator.Send(new GetWarehousesByCompanyIdQuery(paginationModel, companyId));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [SwaggerResponse(200, type: typeof(OMSResponse))]
    [SwaggerResponse(404, type: typeof(OMSResponse))]
    [SwaggerResponse(500, type: typeof(OMSResponse))]
    [HttpPatch, Route("UpdateWarehouse")]
    public async Task<IActionResult> UpdateWarehouse(WarehouseDto warehouseDto)
    {
        var response = await _mediator.Send(new UpdateWarehouseCommand(warehouseDto));                
        return StatusCode(response.ResponseCode, response);
    }


    [Produces("application/json")]
    [SwaggerResponse(200, type: typeof(OMSResponse))]
    [SwaggerResponse(404, type: typeof(OMSResponse))]
    [SwaggerResponse(500, type: typeof(OMSResponse))]
    [HttpDelete, Route("DeleteWarehouse/{companyId}/{warehouseId}")]
    public async Task<IActionResult> DeleteWarehouse(Guid warehouseId, Guid companyId)
    {
        var response = await _mediator.Send(new DeleteWarehouseCommand(warehouseId, companyId));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [SwaggerResponse(201, type: typeof(OMSResponse))]
    [SwaggerResponse(404, type: typeof(OMSResponse))]
    [SwaggerResponse(500, type: typeof(OMSResponse))]
    [HttpPost, Route("CreateWarehouse")]
    public async Task<IActionResult> CreateWarehouse(WarehouseDto warehouseDto)
    {
        var response = await _mediator.Send(new CreateWarehouseCommand(warehouseDto));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpPost, Route("ExportWarehouse")]
    public async Task<IActionResult> ExportWarehouse([FromBody] GetWarehousesRequest request)
    {
        var response = await _mediator.Send(new ExportWarehouseCsvQuery(request.Pagination, request.Filter));
        return File(response.Content, response.ContentType, response.FileName);
    }

    [Produces("application/json")]
    [HttpGet, Route("GetManagerByWarehouseId")]
    public async Task<IActionResult> GetManagerByWarehouseId(Guid warehouseId)
    {
        var response = await _mediator.Send(new GetManagerByWarehouseIdQuery(warehouseId));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [SwaggerResponse(200, type: typeof(OMSResponse))]
    [SwaggerResponse(404, type: typeof(OMSResponse))]
    [HttpGet, Route("GetChildWarehousesByParentId/{id}")]
    public async Task<IActionResult> GetChildWarehousesByParentId(Guid id)
    {
        var response = await _mediator.Send(new GetChildWarehousesByParentIdQuery(id));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [SwaggerResponse(200, type: typeof(OMSResponse))]
    [SwaggerResponse(404, type: typeof(OMSResponse))]
    [HttpGet, Route("GetParentWarehouseByChildIdQuery/{id}")]
    public async Task<IActionResult> GetParentWarehouseByChildId(Guid id)
    {
        var response = await _mediator.Send(new GetParentWarehouseByChildIdQuery(id));
        return StatusCode(response.ResponseCode, response);
    }
}