using BuildingBlocks.Domain.Models;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.Company.Data.Requests.Retailer;
using OMS.WMS.Company.Data.Requests.Retailers;
using OMS.WMS.Company.Data.Responses.Retailers;
using OMS.WMS.Company.Service.Command.Retailer;
using OMS.WMS.Company.Service.Query.Retailer;
using OMS.WMS.Company.Service.Query.RetailerUtilities;

namespace OMS.WMS.Company.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class RetailerController : ControllerBase
{
    private readonly IMediator _mediator;
    public RetailerController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [ProducesResponseType(typeof(List<RetailerProfileResponse>), StatusCodes.Status200OK)]
    [HttpGet, Route("GetRetailers")]
    public async Task<IActionResult> GetAllRetailerProfiles([FromQuery] GetRetailerFilter getRetailerFilter, int page = 1, int pageSize = 20)
    {
        var response = await _mediator.Send(new GetAllRetailerProfilesQuery(page, pageSize, getRetailerFilter));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [ProducesResponseType(typeof(RetailerProfileResponse), StatusCodes.Status200OK)]
    [HttpGet, Route("GetRetailerByRetailerId/{retailerId}")]
    public async Task<IActionResult> GetRetailerByRetailerId(string retailerId)
    {
        var response = await _mediator.Send(new GetRetailerByRetailerIdQuery(retailerId));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [ProducesResponseType(typeof(RetailerProfileResponse), StatusCodes.Status200OK)]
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
    [HttpDelete, Route("DeleteTeller/{retailerId}/{tellerId}")]
    public async Task<IActionResult> DeleteTeller(Guid tellerId, Guid retailerId)
    {
        var response = await _mediator.Send(new DeleteTellerCommand(tellerId, retailerId));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [Produces("application/json")]
    [HttpDelete, Route("DeleteTerminal/{retailerId}/{tellerId}")]
    public async Task<IActionResult> DeleteTerminal(Guid tellerId, Guid retailerId)
    {
        var response = await _mediator.Send(new DeleteTerminalCommand(retailerId, tellerId));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateTellerStatus/{retailerId}/{tellerId}")]
    public async Task<IActionResult> UpdateTellerStatus(UpdateTellerStatusRequest updateTellerStatusRequest, Guid tellerId, Guid retailerId)
    {
        var response = await _mediator.Send(new UpdateTellerStatusCommand(updateTellerStatusRequest, tellerId, retailerId));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateTeller/{retailerId}/{tellerId}")]
    public async Task<IActionResult> UpdateTeller(UpdateTellerRequest updateTellerRequest, Guid tellerId, Guid retailerId)
    {
        var response = await _mediator.Send(new UpdateTellerCommand(updateTellerRequest, tellerId, retailerId));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [Produces("application/json")]
    [HttpPost, Route("CreateTerminal/{retailerId}")]
    public async Task<IActionResult> CreateTerminal(CreateTerminalRequest createTerminalRequest, Guid retailerId)
    {
        var response = await _mediator.Send(new CreateTerminalCommand(createTerminalRequest, retailerId));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [HttpGet, Route("GetRetailerTerminalsByCompanyId/{companyId}")]
    public async Task<IActionResult> GetRetailerTerminalByCompanyId(Guid companyId)
    {
        var response = await _mediator.Send(new GetRetailerTerminalsByCompanyIdQuery(companyId));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [HttpGet, Route("GetTerminalById/{terminalId}")]
    public async Task<IActionResult> GetTerminalById(Guid terminalId)
    {
        var response = await _mediator.Send(new GetTerminalByIdQuery(terminalId));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateTerminal/{retailerId}")]
    public async Task<IActionResult> UpdateTerminal(UpdateTerminalRequest terminalRequest, Guid retailerId)
    {
        var response = await _mediator.Send(new UpdateTerminalCommand(terminalRequest, retailerId));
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

    [HttpGet, Route("GetRetailerTellersByRetailerId/{retailerId}")]
    [ProducesResponseType(typeof(List<RetailerTellerDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetRetailerTellersByRetailerId(Guid retailerId)
    {
        var response = await _mediator.Send(new GetRetailerTellersByRetailerIdQuery(retailerId));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [HttpGet, Route("GetPaymentMethods")]
    [ProducesResponseType(typeof(List<PaymentMethodDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPaymentMethods()
    {
        var response = await _mediator.Send(new GetPaymentMethodsQuery());
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [HttpGet, Route("GetFinancialClasses")]
    [ProducesResponseType(typeof(List<FinancialClassDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetFinancialClasses()
    {
        var response = await _mediator.Send(new GetFinancialClassesQuery());
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [HttpGet, Route("GetRetailerTypes")]
    [ProducesResponseType(typeof(List<RetailerTypeDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetRetailerTypes()
    {
        var response = await _mediator.Send(new GetRetailerTypesQuery());
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [HttpGet, Route("GetStoreTypes")]
    [ProducesResponseType(typeof(List<StoreTypeDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetStoreTypes()
    {
        var response = await _mediator.Send(new GetStoreTypesQuery());
        return StatusCode(response.ResponseCode, response.ResponseData);
    }
}