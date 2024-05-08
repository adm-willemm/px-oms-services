using BuildingBlocks.Domain.Models.Request;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.Workflow.Domain.Models.Queries;
using OMS.WMS.Workflow.Service.Command.CompanyWorkflow;
using OMS.WMS.Workflow.Service.Command.StockTicketWorkflow;

namespace OMS.WMS.Workflow.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CompanyController : ControllerBase
{
    private readonly MediatR.IMediator _mediator;
    public CompanyController(MediatR.IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet, Route("GetWorkflowActions")]
    public async Task<IActionResult> GetWorkflowActions(CancellationToken token = default)
    {
        var response = await _mediator.Send(new Domain.Models.Queries.GetCompanyWorkflowActionsQuery(), token);
        return StatusCode(response.ResponseCode, response);
    }
    [HttpGet, Route("GetWorkflowActionsForCompany/{cid}")]
    public async Task<IActionResult> GetWorkflowActionsForCompany(Guid cid, CancellationToken token = default)
    {
        var response = await _mediator.Send(new Domain.Models.Queries.GetWorkflowActionsForCompanyQuery(cid), token);
        return StatusCode(response.ResponseCode, response);
    }
    [HttpPost, Route("Process")]
    public async Task<IActionResult> Process([FromBody] Domain.Models.Requests.ProcessWorkflowItemRequest request, CancellationToken token = default)
    {
        var response = await _mediator.Send(new Domain.Models.Commands.ProcessCompanyWorkflowCommand(request), token);
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetCompanyWorkflowById/{id}")]
    public async Task<IActionResult> GetCompanyWorkflowById(Guid id)
    {
        var response = await _mediator.Send(new Domain.Models.Queries.GetCompanyWorkflowByIdQuery(id));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPost, Route("CreateCompanyWorkflow")]
    public async Task<IActionResult> CreateCompanyWorkflow(BuildingBlocks.Domain.Models.CompanyWorkflowDto model)
    {
        var response = await _mediator.Send(new CreateCompanyWorkflowCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateCompanyWorkflow")]
    public async Task<IActionResult> UpdateCompanyWorkflow(BuildingBlocks.Domain.Models.CompanyWorkflowDto model)
    {
        var response = await _mediator.Send(new UpdateCompanyWorkflowCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpPost, Route("GetCompanyWorkflows")]
    public async Task<IActionResult> GetCompanyWorkflows([FromBody] GetCompanyWorkFlowsRequest request, CancellationToken token = default)
    {
        var response = await _mediator.Send(new GetAllCompanyWorkFlowsQuery(request.Pagination, request.Filter), token);
        return StatusCode(response.ResponseCode, response);
    }
}
