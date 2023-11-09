using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.WareHouse.Service.Commands.Warehouses;
using Swashbuckle.AspNetCore.Annotations;

namespace OMS.WMS.Warehouse.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class MobileWarehouseController : ControllerBase
{
    private readonly IMediator _mediator;
    public MobileWarehouseController(IMediator mediator) => _mediator = mediator;


    [Produces("application/json")]
    [SwaggerResponse(201, type: typeof(OMSResponse))]
    [SwaggerResponse(404, type: typeof(OMSResponse))]
    [SwaggerResponse(500, type: typeof(OMSResponse))]
    [HttpPost, Route("CreateMobileWarehouse")]
    public async Task<IActionResult> CreateMobileWarehouse(MobileWarehouseDto mobileWarehouseDto)
    {
        var response = await _mediator.Send(new CreateMobileWarehouseCommand(mobileWarehouseDto));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [SwaggerResponse(200, type: typeof(OMSResponse))]
    [SwaggerResponse(404, type: typeof(OMSResponse))]
    [SwaggerResponse(500, type: typeof(OMSResponse))]
    [HttpPatch, Route("UpdateMobileWarehouse")]
    public async Task<IActionResult> UpdateMobileWarehouse(MobileWarehouseDto mobileWarehouseDto)
    {
        var response = await _mediator.Send(new UpdateMobileWarehouseCommand(mobileWarehouseDto));
        return StatusCode(response.ResponseCode, response);
    }
}