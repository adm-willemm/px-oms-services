using BuildingBlocks.Domain.Constants;
using Microsoft.AspNetCore.Mvc;


namespace OMS.WMS.Workflow.Api.Controllers;

using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using MediatR;
using OMS.WMS.Workflow.Service.Command.StockTicket;
using OMS.WMS.Workflow.Service.Query.StockTicket;


[Route("api/[controller]")]
[ApiController]
public class StockTicketWorkflowController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IConfiguration _configuration;

    public StockTicketWorkflowController(
                    IMediator mediator,
                    IConfiguration configuration)
    {
        _mediator = mediator;
        _configuration = configuration;
    }

    [HttpGet, Route("GetStockTicketWorkflows/{processTypeCode}/fromStatusId/{fromStatusId}")]
    public async Task<IActionResult> GetStockTicketWorkflowsByProcessTypeCodeAndFromStatusId(string processTypeCode, int fromStatusId, CancellationToken token = default)
    {
        var response = await _mediator.Send(new GetStockTicketWorkflowsByProcessTypeCodeAndFromStatusIdQuery(processTypeCode, fromStatusId), token);
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetStockTicketWorkflowActions/{stockTicketId}")]
    public async Task<IActionResult> GetStockTicketWorkflowsByProcessTypeCodeAndFromStatusId(Guid stockTicketId, CancellationToken token = default)
    {
        var response = await _mediator.Send(new GetStockTicketWorkflowActionsQuery(stockTicketId), token);
        return StatusCode(response.ResponseCode, response);
    }

    [HttpPost, Route("ProcessStockTicketWorkflow/{stockTicketId}/actionId/{actionId}")]
    public async Task<IActionResult> ProcessStockTicketWorkflow(Guid stockTicketId, int actionId, CancellationToken token = default)
    {
        var response = await _mediator.Send(new ProcessStockTicketWorkflowCommand(stockTicketId, actionId), token);
        return StatusCode(response.ResponseCode, response);
    }
}