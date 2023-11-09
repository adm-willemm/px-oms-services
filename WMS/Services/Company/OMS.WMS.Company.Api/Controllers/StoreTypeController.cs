using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.Company.Service.Query.RetailerUtilities;

namespace OMS.WMS.Company.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class StoreTypeController : ControllerBase
{
    private readonly IMediator _mediator;
    public StoreTypeController(IMediator mediator) => _mediator = mediator;

    [HttpGet, Route("GetStoreTypes")]
    public async Task<IActionResult> GetStoreTypes()
    {
        var response = await _mediator.Send(new GetStoreTypesQuery());
        return StatusCode(response.ResponseCode, response);
    }
}
