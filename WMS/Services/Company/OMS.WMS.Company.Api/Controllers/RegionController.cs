using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.Company.Service.Query.General;

namespace OMS.WMS.Company.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class RegionController : ControllerBase
{
    private readonly IMediator _mediator;
    public RegionController(IMediator mediator) => _mediator = mediator;

    [HttpGet, Route("GetRegions")]
    public async Task<IActionResult> GetRegions(int page = 1, int pageSize = 20)
    {
        var response = await _mediator.Send(new GetRegionsQuery(page, pageSize));
        return StatusCode(response.ResponseCode, response);
    }
}