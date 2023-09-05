using MediatR;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.WareHouse.Service.Query.VehicleTypes;

namespace OMS.WMS.Warehouse.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class VehicleTypeController : ControllerBase
{
    private readonly IMediator _mediator;
    public VehicleTypeController(IMediator mediator) => _mediator = mediator;

    [Produces("application/json")]
    [HttpGet, Route("GetVehicleType")]
    public async Task<IActionResult> GetVehicleType()
    {
        var response = await _mediator.Send(new GetVehicleTypesQuery());
        return StatusCode(response.ResponseCode, response.ResponseData);
    }
}
