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
    [HttpGet, Route("GetRetailers/{page}/{pageSize}")]
    public async Task<IActionResult> GetAllRetailerProfiles(int page, int pageSize, [FromQuery] GetRetailerFilter getRetailerFilter)
    {
        var response = await _mediator.Send(new GetAllRetailerProfilesQuery(page, pageSize, getRetailerFilter));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [Produces("application/json")]
    [HttpGet, Route("GetRetailerByRetailerId/{retailerId}")]
    public async Task<IActionResult> GetRetailerByRetailerId(string retailerId)
    {
        var response = await _mediator.Send(new GetRetailerByRetailerIdQuery(retailerId));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [Produces("application/json")]
    [HttpGet, Route("GetRetailerById/{id}")]
    public async Task<IActionResult> GetRetailerById(Guid id)
    {
        var response = await _mediator.Send(new GetRetailerByIdQuery(id));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [Produces("application/json")]
    [HttpPost, Route("CreateRetailer/{companyId}")]
    public async Task<IActionResult> CreateRetailer(CreateRetailerProfileRequest createRetailerProfileRequest, Guid companyId)
    {
        var response = await _mediator.Send(new CreateRetailerCommand(createRetailerProfileRequest, companyId));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [Produces("application/json")]
    [HttpPost, Route("CreateTeller/{retailerId}")]
    public async Task<IActionResult> CreateTeller(CreateTellerRequest createTellerRequest, Guid retailerId)
    {
        var response = await _mediator.Send(new CreateTellerCommand(createTellerRequest, retailerId));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [Produces("application/json")]
    [HttpPost, Route("CreateTerminal/{retailerId}")]
    public async Task<IActionResult> CreateTerminal(CreateTerminalRequest createTerminalRequest, Guid retailerId)
    {
        var response = await _mediator.Send(new CreateTerminalCommand(createTerminalRequest, retailerId));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateRetailerStatus/{retailerId}")]
    public async Task<IActionResult> UpdateRetailerStatus(UpdateRetailerStatusRequest updateRetailerStatusRequest, Guid retailerId)
    {
        var response = await _mediator.Send(new UpdateRetailerProfileStatusCommand(updateRetailerStatusRequest, retailerId));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateRetailerProfile/{retailerId}")]
    public async Task<IActionResult> UpdateRetailerProfile(UpdateRetailerProfileRequest updateRetailerProfileRequest, Guid retailerId)
    {
        var response = await _mediator.Send(new UpdateRetailerProfileCommand(updateRetailerProfileRequest, retailerId));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [Produces("application/json")]
    [HttpGet, Route("GetRetailerTellersByRetailerId/{retailerId}")]
    public async Task<IActionResult> GetRetailerTellersByRetailerId(Guid retailerId)
    {
        var response = await _mediator.Send(new GetRetailerTellersByRetailerIdQuery(retailerId));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }
}