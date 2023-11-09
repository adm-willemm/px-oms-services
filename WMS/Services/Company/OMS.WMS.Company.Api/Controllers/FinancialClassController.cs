using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.Company.Service.Query.RetailerUtilities;

namespace OMS.WMS.Company.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class FinancialClassController : ControllerBase
{
    private readonly IMediator _mediator;
    public FinancialClassController(IMediator mediator) => _mediator = mediator;

    [HttpGet, Route("GetFinancialClasses")]
    public async Task<IActionResult> GetFinancialClasses()
    {
        var response = await _mediator.Send(new GetFinancialClassesQuery());
        return StatusCode(response.ResponseCode, response);
    }
}