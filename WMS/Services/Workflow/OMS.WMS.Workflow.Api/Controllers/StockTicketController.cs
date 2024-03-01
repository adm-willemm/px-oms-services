
using Microsoft.AspNetCore.Mvc;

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
}