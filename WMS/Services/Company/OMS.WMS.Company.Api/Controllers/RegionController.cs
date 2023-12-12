using Microsoft.AspNetCore.Mvc;
using OMS.WMS.Company.Data.Requests;
using OMS.WMS.Company.Service.Query.Contacts;
using OMS.WMS.Company.Service.Query.General;

namespace OMS.WMS.Company.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class RegionController : ControllerBase
{
    private readonly IMediator _mediator;
    public RegionController(IMediator mediator) => _mediator = mediator;

    [HttpGet, Route("GetRegionById/{regionId}")]
    public async Task<IActionResult> GetRegionById(Guid regionId)
    {
        var response = await _mediator.Send(new GetRegionByIdQuery(regionId));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpPost, Route("GetRegions")]
    public async Task<IActionResult> GetRegions([FromBody] GetRegionsRequest request, CancellationToken token = default)
    {
        var response = await _mediator.Send(new GetAllRegionsQuery(request.Pagination, request.Filter), token);
        return StatusCode(response.ResponseCode, response);
    }
}