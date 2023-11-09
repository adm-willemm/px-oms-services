using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.Company.Service.Query.RetailerUtilities;

namespace OMS.WMS.Company.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TerminalTypeController : ControllerBase
    {
        private readonly IMediator _mediator;
        public TerminalTypeController(IMediator mediator) => _mediator = mediator;

        [HttpGet, Route("GetTerminalTypes")]
        public async Task<IActionResult> GetTerminalTypes()
        {
            var response = await _mediator.Send(new GetTerminalTypesQuery());
            return StatusCode(response.ResponseCode, response);
        }
    }
}
