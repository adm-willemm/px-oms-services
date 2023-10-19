using Microsoft.AspNetCore.Mvc;
using OMS.WMS.Company.Data.Requests.Retailer;
using OMS.WMS.Company.Data.Requests.Retailers;
using OMS.WMS.Company.Service.Command.Retailer;
using OMS.WMS.Company.Service.Query.Retailer;
using OMS.WMS.Company.Service.Query.RetailerUtilities;

namespace OMS.WMS.Company.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class RetailerController : ControllerBase
{
    private readonly IMediator _mediator;
    public RetailerController(IMediator mediator) => _mediator = mediator;

    [HttpGet, Route("GetRetailers")]
    public async Task<IActionResult> GetAllRetailerProfiles([FromQuery] GetRetailerFilter getRetailerFilter, int page = 1, int pageSize = 20)
    {
        var response = await _mediator.Send(new GetAllRetailerProfilesQuery(page, pageSize, getRetailerFilter));
        return StatusCode(response.ResponseCode, response);
    }
   
    [HttpGet, Route("GetRetailerByRetailerId/{retailerId}")]
    public async Task<IActionResult> GetRetailerByRetailerId(string retailerId)
    {
        var response = await _mediator.Send(new GetRetailerByRetailerIdQuery(retailerId));
        return StatusCode(response.ResponseCode, response);
    }
  
    [HttpGet, Route("GetRetailerById/{id}")]
    public async Task<IActionResult> GetRetailerById(Guid id)
    {
        var response = await _mediator.Send(new GetRetailerByIdQuery(id));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetRetailerTerminalsByCompanyId/{companyId}")]
    public async Task<IActionResult> GetRetailerTerminalByCompanyId(Guid companyId, int page = 1, int pageSize = 20)
    {
        var response = await _mediator.Send(new GetRetailerTerminalsByCompanyIdQuery(companyId, page, pageSize));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetTerminalById/{terminalId}")]
    public async Task<IActionResult> GetTerminalById(Guid terminalId)
    {
        var response = await _mediator.Send(new GetTerminalByIdQuery(terminalId));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetRetailerTellersByRetailerId/{retailerId}")]
    public async Task<IActionResult> GetRetailerTellersByRetailerId(Guid retailerId, int page = 1, int pageSize = 20)
    {
        var response = await _mediator.Send(new GetRetailerTellersByRetailerIdQuery(retailerId, page, pageSize));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetRetailerTypes")]
    public async Task<IActionResult> GetRetailerTypes()
    {
        var response = await _mediator.Send(new GetRetailerTypesQuery());
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetAllRetailerStatus")]
    public async Task<IActionResult> GetAllRetailerStatus()
    {
        var response = await _mediator.Send(new GetAllRetailerStatusQuery());
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPost, Route("CreateRetailer")]
    public async Task<IActionResult> CreateRetailer(CreateRetailerProfileRequest createRetailerProfileRequest)
    {
        var response = await _mediator.Send(new CreateRetailerCommand(createRetailerProfileRequest));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPost, Route("CreateTeller")]
    public async Task<IActionResult> CreateTeller(CreateTellerRequest createTellerRequest)
    {
        var response = await _mediator.Send(new CreateTellerCommand(createTellerRequest));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPost, Route("CreateTerminal")]
    public async Task<IActionResult> CreateTerminal(CreateTerminalRequest createTerminalRequest)
    {
        var response = await _mediator.Send(new CreateTerminalCommand(createTerminalRequest));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateTellerStatus")]
    public async Task<IActionResult> UpdateTellerStatus(UpdateTellerStatusRequest updateTellerStatusRequest)
    {
        var response = await _mediator.Send(new UpdateTellerStatusCommand(updateTellerStatusRequest));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateTeller")]
    public async Task<IActionResult> UpdateTeller(UpdateTellerRequest updateTellerRequest)
    {
        var response = await _mediator.Send(new UpdateTellerCommand(updateTellerRequest));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateTerminal")]
    public async Task<IActionResult> UpdateTerminal(UpdateTerminalRequest terminalRequest)
    {
        var response = await _mediator.Send(new UpdateTerminalCommand(terminalRequest));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateRetailerStatus")]
    public async Task<IActionResult> UpdateRetailerStatus(UpdateRetailerStatusRequest updateRetailerStatusRequest)
    {
        var response = await _mediator.Send(new UpdateRetailerProfileStatusCommand(updateRetailerStatusRequest));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateRetailerProfile")]
    public async Task<IActionResult> UpdateRetailerProfile(UpdateRetailerProfileRequest updateRetailerProfileRequest)
    {
        var response = await _mediator.Send(new UpdateRetailerProfileCommand(updateRetailerProfileRequest));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpDelete, Route("DeleteTeller/{retailerId}/{tellerId}")]
    public async Task<IActionResult> DeleteTeller(Guid tellerId, Guid retailerId)
    {
        var response = await _mediator.Send(new DeleteTellerCommand(tellerId, retailerId));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpDelete, Route("DeleteTerminal/{retailerId}/{tellerId}")]
    public async Task<IActionResult> DeleteTerminal(Guid tellerId, Guid retailerId)
    {
        var response = await _mediator.Send(new DeleteTerminalCommand(retailerId, tellerId));
        return StatusCode(response.ResponseCode, response);
    }       
}