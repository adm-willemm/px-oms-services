
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.Workflow.Service.Command.CRMCaseWorkflow;

namespace OMS.WMS.Workflow.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CRMCaseController : ControllerBase
{
    private readonly MediatR.IMediator _mediator;
    public CRMCaseController(MediatR.IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet, Route("GetWorkflowActions")]
    public async Task<IActionResult> GetWorkflowActions(CancellationToken token = default)
    {
        var response = await _mediator.Send(new Domain.Models.Queries.GetCRMCaseWorkflowActionsQuery(), token);
        return StatusCode(response.ResponseCode, response);
    }
    [HttpGet, Route("GetWorkflowActionsForCRMCase/{crmcaseid}")]
    public async Task<IActionResult> GetWorkflowActionsForCRMCase(Guid crmcaseid, CancellationToken token = default)
    {
        var response = await _mediator.Send(new Domain.Models.Queries.GetWorkflowActionsForCRMCaseQuery(crmcaseid), token);
        return StatusCode(response.ResponseCode, response);
    }
    [HttpGet, Route("GetCurrentWorkflowStep/{crmcaseid}")]
    public async Task<IActionResult> GetCurrentWorkflowStep(Guid crmcaseid, CancellationToken token = default)
    {
        var response = await _mediator.Send(new Domain.Models.Queries.GetCurrentWorkflowStepQuery(crmcaseid), token);
        return StatusCode(response.ResponseCode, response);
    }
    [HttpPost, Route("Process")]
    public async Task<IActionResult> Process([FromBody] Domain.Models.Requests.ProcessWorkflowItemRequest request, CancellationToken token = default)
    {
        var response = await _mediator.Send(new Domain.Models.Commands.ProcessCRMCaseWorkflowCommand(request), token);
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetCRMCaseWorkflows")]
    public async Task<IActionResult> GetCRMCaseWorkflows(CancellationToken token = default)
    {
        var response = await _mediator.Send(new Domain.Models.Queries.GetCRMCaseWorkflowsQuery(), token);
        return StatusCode(response.ResponseCode, response);
    }
    [HttpGet, Route("GetCRMCaseWorkflowById/{id}")]
    public async Task<IActionResult> GetCRMCaseWorkflowById(Guid id)
    {
        var response = await _mediator.Send(new Domain.Models.Queries.GetCRMCaseWorkflowByIdQuery(id));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPost, Route("CreateCRMCaseWorkflow")]
    public async Task<IActionResult> CreateCRMCaseWorkflow(BuildingBlocks.Domain.Models.CRMCaseWorkflowDto model)
    {
        var response = await _mediator.Send(new CreateCRMCaseWorkflowCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateCRMCaseWorkflow")]
    public async Task<IActionResult> UpdateCRMCaseWorkflow(BuildingBlocks.Domain.Models.CRMCaseWorkflowDto model)
    {
        var response = await _mediator.Send(new UpdateCRMCaseWorkflowCommand(model));
        return StatusCode(response.ResponseCode, response);
    }
}