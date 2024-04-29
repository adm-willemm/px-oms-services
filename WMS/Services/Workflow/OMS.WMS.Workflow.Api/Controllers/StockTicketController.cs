
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.Workflow.Service.Command.StockTicketWorkflow;

namespace OMS.WMS.Workflow.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class StockTicketController : ControllerBase
{
    private readonly MediatR.IMediator _mediator;
    public StockTicketController(MediatR.IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet, Route("GetWorkflowActions")]
    public async Task<IActionResult> GetWorkflowActions(CancellationToken token = default)
    {
        var response = await _mediator.Send(new Domain.Models.Queries.GetStockTicketWorkflowActionsQuery(), token);
        return StatusCode(response.ResponseCode, response);
    }
    [HttpGet, Route("GetWorkflowActionsForStockTicket/{stid}")]
    public async Task<IActionResult> GetWorkflowActionsForStockTicket(Guid stid, CancellationToken token = default)
    {
        var response = await _mediator.Send(new Domain.Models.Queries.GetWorkflowActionsForStockTicketQuery(stid), token);
        return StatusCode(response.ResponseCode, response);
    }
    [HttpGet, Route("GetCurrentWorkflowStep/{stid}")]
    public async Task<IActionResult> GetCurrentWorkflowStep(Guid stid, CancellationToken token = default)
    {
        var response = await _mediator.Send(new Domain.Models.Queries.GetCurrentWorkflowStepQuery(stid), token);
        return StatusCode(response.ResponseCode, response);
    }
    [HttpPost, Route("Process")]
    public async Task<IActionResult> Process([FromBody] Domain.Models.Requests.ProcessWorkflowItemRequest request, CancellationToken token = default)
    {
        var response = await _mediator.Send(new Domain.Models.Commands.ProcessStockTicketWorkflowCommand(request), token);
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetStockTicketWorkflows")]
    public async Task<IActionResult> GetStockTicketWorkflows(CancellationToken token = default)
    {
        var response = await _mediator.Send(new Domain.Models.Queries.GetStockTicketWorkflowsQuery(), token);
        return StatusCode(response.ResponseCode, response);
    }
    [HttpGet, Route("GetStockTicketWorkflowById/{id}")]
    public async Task<IActionResult> GetStockTicketWorkflowById(Guid id)
    {
        var response = await _mediator.Send(new Domain.Models.Queries.GetStockTicketWorkflowByIdQuery(id));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPost, Route("CreateStockTicketWorkflow")]
    public async Task<IActionResult> CreateStockTicketWorkflow(BuildingBlocks.Domain.Models.StockTicketWorkflowDto model)
    {
        var response = await _mediator.Send(new CreateStockTicketWorkflowCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateStockTicketWorkflow")]
    public async Task<IActionResult> UpdateStockTicketWorkflow(BuildingBlocks.Domain.Models.StockTicketWorkflowDto model)
    {
        var response = await _mediator.Send(new UpdateStockTicketWorkflowCommand(model));
        return StatusCode(response.ResponseCode, response);
    }
}