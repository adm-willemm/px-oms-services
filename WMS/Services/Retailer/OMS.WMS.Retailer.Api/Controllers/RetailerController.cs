using BuildingBlocks.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.Retailer.Data.Requests.Retailer;
using OMS.WMS.Retailer.Service.Command;
using OMS.WMS.Retailer.Service.Query;
using OMS.WMS.Retailer.Service.Query.Retailer;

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

        [Produces("application/json")]
        [HttpGet, Route("GetRetailerById/{id}")]
        public async Task<IActionResult> GetRetailerById(Guid id)
        {
            var response = await _mediator.Send(new GetRetailerByIdQuery(id));
            if (!response.Success)
                return await ResponseHandler.BadRequest(response);

            return await ResponseHandler.Success(response);
        }

        [Produces("application/json")]
        [HttpPost, Route("CreateRetailer")]
        public async Task<IActionResult> CreateRetailer(CreateRetailerProfileRequest createRetailerProfileRequest)
        {
           if(!ModelState.IsValid)
                return await ResponseHandler.BadRequest(ModelState);

            var response = await _mediator.Send(new CreateRetailerCommand(createRetailerProfileRequest));

            if (!response.Success)
                return await ResponseHandler.BadRequest(response);

            return await ResponseHandler.Created(response);
        }
    }
}