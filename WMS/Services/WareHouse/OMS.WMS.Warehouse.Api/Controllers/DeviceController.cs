using MediatR;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.WareHouse.Service.Query.Device;

namespace OMS.WMS.Warehouse.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class DeviceController : ControllerBase
{
    private readonly IMediator _mediator;
    public DeviceController(IMediator mediator)  => _mediator = mediator;

    [Produces("application/json")]
    [HttpGet, Route("GetDevicesByCompanyId/{companyId}")]
    public async Task<IActionResult> GetDevicesByCompanyId(Guid companyId)
    {
        var response = await _mediator.Send(new GetDeviceByCompanyIdQuery(companyId));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }
}
