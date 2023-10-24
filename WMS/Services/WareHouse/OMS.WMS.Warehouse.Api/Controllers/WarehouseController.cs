using BuildingBlocks.Domain.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.WareHouse.Service.Commands.Warehouses;
using OMS.WMS.WareHouse.Service.Query.Warehouses;

namespace OMS.WMS.Warehouse.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class WarehouseController : ControllerBase
{
    private readonly IMediator _mediator;
    public WarehouseController(IMediator mediator) => _mediator = mediator;


    [Produces("application/json")]
    [HttpGet, Route("GetAllWarehouses")]
    public async Task<IActionResult> GetAllWarehouses([FromQuery] PaginationModel paginationModel, GetWarehousesFilter getWarehousesFilter)
    {
        var response = await _mediator.Send(new GetAllWarehousesQuery(paginationModel, getWarehousesFilter));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [Produces("application/json")]
    [HttpGet, Route("GetWarehouseById/{warehouseId}")]
    public async Task<IActionResult> GetWarehouseById(Guid warehouseId)
    {
        var response = await _mediator.Send(new GetWarehouseByIdQuery(warehouseId));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [Produces("application/json")]
    [HttpGet, Route("GetWarehousesByCompanyId/{companyId}")]
    public async Task<IActionResult> GetWarehousesByCompanyId([FromQuery] PaginationModel paginationModel, Guid companyId)
    {
        var response = await _mediator.Send(new GetWarehousesByCompanyIdQuery(paginationModel, companyId));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateWarehouse")]
    public async Task<IActionResult> UpdateWarehouse(WarehouseDto warehouseDto)
    {
        var response = await _mediator.Send(new UpdateWarehouseCommand(warehouseDto));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }


    [Produces("application/json")]
    [HttpDelete, Route("DeleteWarehouse/{companyId}/{warehouseId}")]
    public async Task<IActionResult> DeleteWarehouse(Guid warehouseId, Guid companyId)
    {
        var response = await _mediator.Send(new DeleteWarehouseCommand(warehouseId, companyId));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [Produces("application/json")]
    [HttpPost, Route("CreateWarehouse")]
    public async Task<IActionResult> CreateWarehouse(WarehouseDto warehouseDto)
    {
        var response = await _mediator.Send(new CreateWarehouseCommand(warehouseDto));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [HttpGet, Route("ExportWarehouse")]
    public async Task<IActionResult> ExportWarehouse([FromQuery] PaginationModel paginationModel, GetWarehousesFilter getWarehousesFilter)
    {
        var response = await _mediator.Send(new ExportWarehouseCsvQuery(paginationModel, getWarehousesFilter));
        return File(response.Content, response.ContentType, response.FileName);
    }
}