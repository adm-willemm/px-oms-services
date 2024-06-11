using Microsoft.AspNetCore.Mvc;
using OMS.WMS.Company.Data.Filters;
using OMS.WMS.Company.Data.Requests;
using OMS.WMS.Company.Service.Command.Retailer;
using OMS.WMS.Company.Service.Query.Company;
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
    public async Task<IActionResult> GetAllRetailerProfiles([FromQuery] GetRetailerProfileFilter filter, int page = 1, int pageSize = 20)
    {
        var response = await _mediator.Send(new GetAllRetailerProfilesQuery(page, pageSize, filter));
        return StatusCode(response.ResponseCode, response);
    }
   
    [HttpGet, Route("GetRetailerProfileByRetailerId/{retailerId}")]
    public async Task<IActionResult> GetRetailerByRetailerId(string retailerId)
    {
        var response = await _mediator.Send(new GetRetailerByRetailerIdQuery(retailerId));        
        return StatusCode(response.ResponseCode, response);
    }
  
    [HttpGet, Route("GetRetailerProfileById/{id}")]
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

    [HttpGet, Route("GetRetailerTerminalById/{terminalId}")]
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

    [HttpGet, Route("GetRetailerProfileStatuses")]
    public async Task<IActionResult> GetAllRetailerStatus()
    {
        var response = await _mediator.Send(new GetAllRetailerStatusQuery());
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetITCRiskTypes")]
    public async Task<IActionResult> GetITCRiskTypes()
    {
        var response = await _mediator.Send(new GetITCStatusesQuery());
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetOnlineTypes")]
    public async Task<IActionResult> GetOnlineTypes()
    {
        var response = await _mediator.Send(new GetOnlineTypesQuery());
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetCashingTypes")]
    public async Task<IActionResult> GetCashingTypes()
    {
        var response = await _mediator.Send(new GetCashingTypesQuery());
        return StatusCode(response.ResponseCode, response);
    }
    [HttpGet, Route("GetFinancialClasses")]
    public async Task<IActionResult> GetFinancialClasses()
    {
        var response = await _mediator.Send(new Service.Query.RetailerUtilities.GetFinancialClassesQuery());
        return StatusCode(response.ResponseCode, response);
    }
    [HttpGet, Route("GetCommissionClasses")]
    public async Task<IActionResult> GetCommissionClasses()
    {
        var response = await _mediator.Send(new Service.Query.RetailerUtilities.GetCommissionClassesQuery());
        return StatusCode(response.ResponseCode, response);
    }
    [Produces("application/json")]
    [HttpPost, Route("CreateRetailer")]
    public async Task<IActionResult> CreateRetailer(BuildingBlocks.Domain.Models.RetailerProfileDto model)
    {
        var response = await _mediator.Send(new CreateRetailerCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPost, Route("CreateRetailerTeller")]
    public async Task<IActionResult> CreateTeller(BuildingBlocks.Domain.Models.RetailerTellerDto model)
    {
        var response = await _mediator.Send(new CreateTellerCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPost, Route("CreateRetailerTerminal")]
    public async Task<IActionResult> CreateTerminal(BuildingBlocks.Domain.Models.RetailerTerminalDto model)
    {
        var response = await _mediator.Send(new CreateTerminalCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    //[Produces("application/json")]
    //[HttpPatch, Route("UpdateTellerStatus")]
    //public async Task<IActionResult> UpdateTellerStatus(UpdateTellerStatusRequest updateTellerStatusRequest)
    //{
    //    var response = await _mediator.Send(new UpdateTellerStatusCommand(updateTellerStatusRequest));
    //    return StatusCode(response.ResponseCode, response);
    //}

    [Produces("application/json")]
    [HttpPatch, Route("UpdateRetailerTeller")]
    public async Task<IActionResult> UpdateTeller(BuildingBlocks.Domain.Models.RetailerTellerDto model)
    {
        var response = await _mediator.Send(new UpdateTellerCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateRetailerTerminal")]
    public async Task<IActionResult> UpdateTerminal(BuildingBlocks.Domain.Models.RetailerTerminalDto model)
    {
        var response = await _mediator.Send(new UpdateTerminalCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    //[Produces("application/json")]
    //[HttpPatch, Route("UpdateRetailerStatus")]
    //public async Task<IActionResult> UpdateRetailerStatus(UpdateRetailerStatusRequest updateRetailerStatusRequest)
    //{
    //    var response = await _mediator.Send(new UpdateRetailerProfileStatusCommand(updateRetailerStatusRequest));
    //    return StatusCode(response.ResponseCode, response);
    //}

    [Produces("application/json")]
    [HttpPatch, Route("UpdateRetailerProfile")]
    public async Task<IActionResult> UpdateRetailerProfile(BuildingBlocks.Domain.Models.RetailerProfileDto model)
    {
        var response = await _mediator.Send(new UpdateRetailerProfileCommand(model));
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

    [HttpGet, Route("GetRetailerTellerById/{id}")]
    public async Task<IActionResult> GetTellerById(Guid id)
    {
        var response = await _mediator.Send(new GetTellerByIdQuery(id));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpPost, Route("GetRetailerTerminals")]
    public async Task<IActionResult> GetRetailerTerminals([FromBody] GetRetailerTerminalsRequest request, CancellationToken token = default)
    {
        var response = await _mediator.Send(new GetAllRetailerTerminalsQuery(request.Pagination, request.Filter), token);
        return StatusCode(response.ResponseCode, response);
    }

    [HttpPost, Route("GetRetailerTellers")]
    public async Task<IActionResult> GetRetailerTellers([FromBody] GetRetailerTellersRequest request, CancellationToken token = default)
    {
        var response = await _mediator.Send(new GetAllRetailerTellersQuery(request.Pagination, request.Filter), token);
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetRetailerTerminalTellerCountByCompanyId/{id}")]
    public async Task<IActionResult> GetRetailerTerminalTellerCountByCompanyId(Guid id)
    {
        var response = await _mediator.Send(new GetRetailerTerminalTellerCountByCompanyIdQuery(id));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetTellerTypes")]
    public async Task<IActionResult> GetTellerTypes(CancellationToken token = default)
    {
        var response = await _mediator.Send(new GetRetailerTellerTypesQuery(), token);
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetRetailerProfileAuditByIdAndVersionId/{id}/versionId/{versionId}")]
    public async Task<IActionResult> GetRetailerProfileAuditByIdAndVersionId(Guid id, int versionId)
    {
        var response = await _mediator.Send(new GetRetailerProfileAuditByIdAndVersionIdQuery(id, versionId));
        return StatusCode(response.ResponseCode, response);
    }
}