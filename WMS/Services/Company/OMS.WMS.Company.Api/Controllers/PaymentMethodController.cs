using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.Company.Service.Query.RetailerUtilities;

namespace OMS.WMS.Company.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class PaymentMethodController : ControllerBase
{
    private readonly IMediator _mediator;
    public PaymentMethodController(IMediator mediator) => _mediator = mediator;


    [HttpGet, Route("GetPaymentMethods")]
    public async Task<IActionResult> GetPaymentMethods()
    {
        var response = await _mediator.Send(new GetPaymentMethodsQuery());
        return StatusCode(response.ResponseCode, response);
    }
}

