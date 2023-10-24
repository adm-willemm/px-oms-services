using MediatR;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.Warehouse.Data.Models.Requests.MobileWarehouse;
using OMS.WMS.Warehouse.Data.Models.Requests.WarehouseLocations;
using OMS.WMS.Warehouse.Data.Models.Requests.Warehouses;
using OMS.WMS.WareHouse.Service.Commands.WarehouseLocations;
using OMS.WMS.WareHouse.Service.Commands.Warehouses;
using OMS.WMS.WareHouse.Service.Query.WarehouseLocations;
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
    public async Task<IActionResult> GetAllWarehouses([FromQuery] WarehouseFilters warehouseFilters, int page = 1, int pageSize = 20)
    {
        var response = await _mediator.Send(new GetAllWarehousesQuery(page, pageSize, warehouseFilters));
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
    public async Task<IActionResult> GetWarehousesByCompanyId(Guid companyId, int page = 1, int pageSize = 20)
    {
        var response = await _mediator.Send(new GetWarehousesByCompanyIdQuery(page, pageSize, companyId));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateWarehouse/{companyId}/{warehouseId}")]
    public async Task<IActionResult> UpdateWarehouse(UpdateWarehouseRequest updateWarehouseRequest, Guid companyId , Guid warehouseId)
    {
        var response = await _mediator.Send(new UpdateWarehouseCommand(updateWarehouseRequest, companyId, warehouseId));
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
    [HttpPost, Route("CreateMobileWarehouse")]
    public async Task<IActionResult> CreateMobileWarehouse(CreateMobileWarehouseRequest createWarehouseRequest)
    {
        var response = await _mediator.Send(new CreateMobileWarehouseCommand(createWarehouseRequest));
        return StatusCode(response.ResponseCode, response);
    }


    [Produces("application/json")] 
    [HttpPatch, Route("UpdateMobileWarehouse")]
    public async Task<IActionResult> UpdateMobileWarehouse(UpdateMobileWarehouseRequest updateMobileWarehouseRequest)
    {
        var response = await _mediator.Send(new UpdateMobileWarehouseCommand(updateMobileWarehouseRequest));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateWarehouseLocationStatus/{warehouseId}/{warehouseLocationId}")]
    public async Task<IActionResult> UpdateWarehouseLocationStatus(UpdateWarehouseLocationStatusRequest warehouseLocationStatusRequest, Guid warehouseId, Guid warehouseLocationId)
    {
        var response = await _mediator.Send(new UpdateWarehouseLocationStatusCommand(warehouseLocationStatusRequest, warehouseLocationId, warehouseId));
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
    [HttpPost, Route("CreateWarehouseLocation/{warehouseId}")]
    public async Task<IActionResult> CreateWarehouseLocation(CreateWarehouseLocationRequest createWarehouseLocationRequest, Guid warehouseId)
    {
        var response = await _mediator.Send(new CreateWareHouseLocationCommand(createWarehouseLocationRequest, warehouseId));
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
        var response = await _mediator.Send(new GetWareHouseLocationsByWareHouseIdQuery(warehouseId,page, pageSize));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateWarehouseLocation/{warehouseId}/{warehouseLocationId}")]
    public async Task<IActionResult> UpdateWarehouseLocation(UpdateWarehouseLocationRequest updateWarehouseLocationRequest, Guid warehouseId, Guid warehouseLocationId)
    {
        var response = await _mediator.Send(new UpdateWarehouseLocationCommand(updateWarehouseLocationRequest, warehouseLocationId, warehouseId));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [HttpGet, Route("ExportWarehouse")]
    public async Task<IActionResult> ExportWarehouse([FromQuery] WarehouseFilters warehouseFilters, int page = 1, int pageSize = 20)
    {
        var response = await _mediator.Send(new ExportWarehouseCsvQuery(page, pageSize, warehouseFilters));
        return File(response.Content, response.ContentType, response.FileName);
    }
}