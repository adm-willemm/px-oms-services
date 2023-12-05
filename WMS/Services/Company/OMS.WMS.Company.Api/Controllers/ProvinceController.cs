using Microsoft.AspNetCore.Mvc;
using OMS.WMS.Company.Service.Query.General;

namespace OMS.WMS.Company.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProvinceController : ControllerBase
{
    private readonly IMediator _mediator;
    public ProvinceController(IMediator mediator) => _mediator = mediator;

    [HttpGet, Route("GetProvinces")]
    public async Task<IActionResult> GetProvinces(int page = 1, int pageSize = 20)
    {
        var response = await _mediator.Send(new GetProvincesQuery(page, pageSize));
        return StatusCode(response.ResponseCode, response);
    }
}