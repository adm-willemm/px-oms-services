using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.Company.Service.Query.CompanyUtilities;

namespace OMS.WMS.Company.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class RouteController : ControllerBase
{
    private readonly IMediator _mediator;
    public RouteController(IMediator mediator) => _mediator = mediator;

    [HttpGet, Route("GetRoutes")]
    public async Task<IActionResult> GetRoutes()
    {
        var response = await _mediator.Send(new GetRoutesQuery());
        return StatusCode(response.ResponseCode, response);
    }
}