using BuildingBlocks.Infrastructure;
using MediatR;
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
            var response = _mediator.Send(new GetRetailerByRetailerIdQuery(retailerId));
            if(response is null)
                return await ResponseHandler.NoContent();

            return await ResponseHandler.Success(response);
        }
    }
}