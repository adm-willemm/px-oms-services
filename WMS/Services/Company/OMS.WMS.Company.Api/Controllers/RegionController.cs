using Microsoft.AspNetCore.Mvc;
using OMS.WMS.Company.Service.Query.General;

namespace OMS.WMS.Company.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class RegionController : ControllerBase
{
    private readonly IMediator _mediator;
    public RegionController(IMediator mediator) => _mediator = mediator;

    [HttpGet, Route("GetRegions")]
    public async Task<IActionResult> GetRegions()
    {
        var response = await _mediator.Send(new GetRegionsQuery());
        return StatusCode(response.ResponseCode, response.ResponseData);
    }
}