
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.Workflow.Service.Command.JobCardWorkflow;

namespace OMS.WMS.Workflow.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class JobCardController : ControllerBase
{
    private readonly MediatR.IMediator _mediator;
    public JobCardController(MediatR.IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet, Route("GetWorkflowActions")]
    public async Task<IActionResult> GetWorkflowActions(CancellationToken token = default)
    {
        var response = await _mediator.Send(new Domain.Models.Queries.GetJobCardWorkflowActionsQuery(), token);
        return StatusCode(response.ResponseCode, response);
    }
    [HttpGet, Route("GetWorkflowActionsForJobCard/{jcid}")]
    public async Task<IActionResult> GetWorkflowActionsForJobCard(Guid jcid, CancellationToken token = default)
    {
        var response = await _mediator.Send(new Domain.Models.Queries.GetWorkflowActionsForJobCardQuery(jcid), token);
        return StatusCode(response.ResponseCode, response);
    }
    [HttpGet, Route("GetCurrentWorkflowStep/{jcid}")]
    public async Task<IActionResult> GetCurrentWorkflowStep(Guid jcid, CancellationToken token = default)
    {
        var response = await _mediator.Send(new Domain.Models.Queries.GetCurrentWorkflowStepQuery(jcid), token);
        return StatusCode(response.ResponseCode, response);
    }
    [HttpPost, Route("Process")]
    public async Task<IActionResult> Process([FromBody] Domain.Models.Requests.ProcessWorkflowItemRequest request, CancellationToken token = default)
    {
        var response = await _mediator.Send(new Domain.Models.Commands.ProcessJobCardWorkflowCommand(request), token);
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetJobCardWorkflows")]
    public async Task<IActionResult> GetJobCardWorkflows(CancellationToken token = default)
    {
        var response = await _mediator.Send(new Domain.Models.Queries.GetJobCardWorkflowsQuery(), token);
        return StatusCode(response.ResponseCode, response);
    }
    [HttpGet, Route("GetJobCardWorkflowById/{id}")]
    public async Task<IActionResult> GetJobCardWorkflowById(Guid id)
    {
        var response = await _mediator.Send(new Domain.Models.Queries.GetJobCardWorkflowByIdQuery(id));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPost, Route("CreateJobCardWorkflow")]
    public async Task<IActionResult> CreateJobCardWorkflow(BuildingBlocks.Domain.Models.JobCardWorkflowDto model)
    {
        var response = await _mediator.Send(new CreateJobCardWorkflowCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateJobCardWorkflow")]
    public async Task<IActionResult> UpdateJobCardWorkflow(BuildingBlocks.Domain.Models.JobCardWorkflowDto model)
    {
        var response = await _mediator.Send(new UpdateJobCardWorkflowCommand(model));
        return StatusCode(response.ResponseCode, response);
    }
}