
using BuildingBlocks.Domain.Models.Request;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.Workflow.Domain.Models.Queries;
using OMS.WMS.Workflow.Service.Command.StockTicketWorkflow;

namespace OMS.WMS.Workflow.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class WorkflowsTypeController : ControllerBase
{
    private readonly MediatR.IMediator _mediator;
    public WorkflowsTypeController(MediatR.IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet, Route("GetWorkflows")]
    public async Task<IActionResult> GetWorkflows(CancellationToken token = default)
    {
        var response = await _mediator.Send(new Domain.Models.Queries.GetWorkflowsQuery(), token);
        return StatusCode(response.ResponseCode, response);
    }

    [HttpPost, Route("GetStockTicketWorkflows")]
    public async Task<IActionResult> GetWorkflows([FromBody] GetWorkFlowsRequest request, CancellationToken token = default)
    {
        var response = await _mediator.Send(new GetAllStockTicketWorkFlowsQuery(request.Pagination, request.Filter), token);
        return StatusCode(response.ResponseCode, response);
    }
}