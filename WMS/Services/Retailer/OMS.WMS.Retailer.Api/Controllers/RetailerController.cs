using BuildingBlocks.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.Retailer.Data.Requests.Retailer;
using OMS.WMS.Retailer.Data.Requests.Retailers;
using OMS.WMS.Retailer.Service.Command.Retailer;
using OMS.WMS.Retailer.Service.Query.Retailer;

namespace OMS.WMS.Retailer.Api.Controllers;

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
            return await ResponseHandler.NotFound(response);

        return await ResponseHandler.Success(response);
    }

    [Produces("application/json")]
    [HttpGet, Route("GetRetailerById/{id}")]
    public async Task<IActionResult> GetRetailerById(Guid id)
    {
        var response = await _mediator.Send(new GetRetailerByIdQuery(id));
        if (!response.Success)
            return await ResponseHandler.NotFound(response);

        return await ResponseHandler.Success(response);
    }

    [Produces("application/json")]
    [HttpPost, Route("CreateRetailer")]
    public async Task<IActionResult> CreateRetailer(CreateRetailerProfileRequest createRetailerProfileRequest)
    {
       if(!ModelState.IsValid)
            return await ResponseHandler.BadRequest(ModelState);

        var response = await _mediator.Send(new CreateRetailerCommand(createRetailerProfileRequest));
        return Ok(response);
    }

    [Produces("application/json")]
    [HttpPost, Route("CreateTeller/{retailerId}")]
    public async Task<IActionResult> CreateTeller(List<CreateTellerRequest> createTellerRequest, Guid retailerId)
    {
        if (!ModelState.IsValid)
            return await ResponseHandler.BadRequest(ModelState);

        var response = await _mediator.Send(new CreateTellerCommand(createTellerRequest, retailerId));

        if (!response.Success)
            return await ResponseHandler.BadRequest(response);

        return await ResponseHandler.Created(response);
    }

    [Produces("application/json")]
    [HttpPost, Route("CreateTerminal/{retailerId}")]
    public async Task<IActionResult> CreateTerminal(List<CreateTerminalRequest> createTerminalRequest, Guid retailerId)
    {
        if (!ModelState.IsValid)
            return await ResponseHandler.BadRequest(ModelState);

        var response = await _mediator.Send(new CreateTerminalCommand(createTerminalRequest, retailerId));

        if (!response.Success)
            return await ResponseHandler.BadRequest(response);

        return await ResponseHandler.Created(response);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateRetailerStatus/{retailerId}")]
    public async Task<IActionResult> UpdateRetailerStatus(UpdateRetailerStatusRequest updateRetailerStatusRequest, Guid retailerId)
    {
        if (!ModelState.IsValid)
            return await ResponseHandler.BadRequest(ModelState);

        var response = await _mediator.Send(new UpdateRetailerProfileStatusCommand(updateRetailerStatusRequest, retailerId));

        return Ok(response);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateRetailerProfileCommand/{retailerId}")]
    public async Task<IActionResult> UpdateRetailerProfile(UpdateRetailerProfileRequest updateRetailerProfileRequest, Guid retailerId)
    {
        if (!ModelState.IsValid)
            return await ResponseHandler.BadRequest(ModelState);

        var response = await _mediator.Send(new UpdateRetailerProfileCommand(updateRetailerProfileRequest, retailerId));

        return Ok(response);
    }
}