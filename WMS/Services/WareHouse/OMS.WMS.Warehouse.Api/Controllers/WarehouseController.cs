using MediatR;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.Warehouse.Data.Requests.Warehouses;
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
    public async Task<IActionResult> GetAllWarehouses(int page = 1, int pageSize = 20)
    {
        var response = await _mediator.Send(new GetAllWarehousesQuery(page, pageSize));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [Produces("application/json")]
    [HttpGet, Route("GetWarehousesByCompanyId/{companyId}")]
    public async Task<IActionResult> GetWarehousesByCompanyId(Guid companyId, int page = 1, int pageSize = 20)
    {
        var response = await _mediator.Send(new GetWarehousesByCompanyIdQuery(page, pageSize, companyId));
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
    [HttpPatch, Route("UpdateWarehouseStatus/{companyId}/{warehouseId}")]
    public async Task<IActionResult> UpdateWarehouseStatus(UpdateWarehouseStatusRequest updateWarehouseStatusRequest, Guid warehouseId, Guid companyId)
    {
        var response = await _mediator.Send(new UpdateWarehouseStatusCommand(updateWarehouseStatusRequest, warehouseId, companyId));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [Produces("application/json")]
    [HttpPost, Route("CreateWarehouse/{companyId}")]
    public async Task<IActionResult> CreateWarehouse(CreateWarehouseRequest createWarehouseRequest, Guid companyId)
    {
        var response = await _mediator.Send(new CreateWarehouseCommand(createWarehouseRequest, companyId));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [Produces("application/json")]
    [HttpPost, Route("CreateMobileWarehouse/{companyId}/{warehouseId}")]
    public async Task<IActionResult> CreateMobileWarehouse(CreateMobileWarehouseRequest createWarehouseRequest, Guid companyId, Guid warehouseId)
    {
        var response = await _mediator.Send(new CreateMobileWarehouseCommand(createWarehouseRequest,warehouseId, companyId));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }


    [Produces("application/json")]
    [HttpPatch, Route("UpdateMobileWarehouse/{companyId}/{warehouseId}")]
    public async Task<IActionResult> UpdateMobileWarehouse(UpdateMobileWarehouseRequest updateMobileWarehouseRequest, Guid companyId, Guid warehouseId)
    {
        var response = await _mediator.Send(new UpdateMobileWarehouseCommand(updateMobileWarehouseRequest, warehouseId, companyId));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }
}