using BuildingBlocks.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.Retailer.Service.Query;

namespace OMS.WMS.Retailer.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RetailerController : ControllerBase
    {
        private readonly IMediator _mediator;
        public RetailerController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [Produces("application/json")]
        [HttpGet, Route("GetRetailerByRetailerId/{retailerId}")]
        public async Task<IActionResult> GetRetailerByRetailerId(string retailerId)
        {
            var response = await _mediator.Send(new GetRetailerByRetailerIdQuery(retailerId));
            if(!response.Success)
                return await ResponseHandler.BadRequest(response);

            return await ResponseHandler.Success(response);
        }
    }
}