using BuildingBlocks.Domain.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.WareHouse.Service.Commands.Warehouses;

namespace OMS.WMS.Warehouse.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class MobileWarehouseController : ControllerBase
{
    private readonly IMediator _mediator;
    public MobileWarehouseController(IMediator mediator) => _mediator = mediator;


    [Produces("application/json")]
    [HttpPost, Route("CreateMobileWarehouse")]
    public async Task<IActionResult> CreateMobileWarehouse(MobileWarehouseDto mobileWarehouseDto)
    {
        var response = await _mediator.Send(new CreateMobileWarehouseCommand(mobileWarehouseDto));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateMobileWarehouse")]
    public async Task<IActionResult> UpdateMobileWarehouse(MobileWarehouseDto mobileWarehouseDto)
    {
        var response = await _mediator.Send(new UpdateMobileWarehouseCommand(mobileWarehouseDto));
        return StatusCode(response.ResponseCode, response);
    }
}