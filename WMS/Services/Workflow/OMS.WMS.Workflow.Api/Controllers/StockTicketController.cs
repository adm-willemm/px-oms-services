
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.Workflow.Domain.Models.Commands;
using OMS.WMS.Workflow.Domain.Models.Requests;
using System;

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
    //[HttpPost, Route("Process")]
    //public async Task<IActionResult> Process([FromBody] Domain.Models.Requests.ProcessWorkflowItemRequest request, CancellationToken token = default)
    //{
    //    if (request.ActionId == 3)
    //    {
    //        DispatchActionModel actionModel = (DispatchActionModel)request.ActionModel;

    //        var response = await _mediator.Send(new Domain.Models.Commands.ProcessStockTicketWorkflowCommand(request, { typed model in here! }), token);

    //        return StatusCode(response.ResponseCode, response);

    //    }

    //    var response = await _mediator.Send(new Domain.Models.Commands.ProcessStockTicketWorkflowCommand(request, { typed model in here! }), token);

    //    return StatusCode(response.ResponseCode, response);
    //}
    //[HttpPost, Route("Process")]
    //public async Task<IActionResult> Process<TActionModel>([FromBody] ProcessWorkflowItemRequest<TActionModel> request, CancellationToken token = default) where TActionModel : WorkflowActionModel
    //{
    //    // Ensure the request is valid
    //    if (!ModelState.IsValid || request.ActionModel == null || !request.ActionModel.IsValid())
    //    {
    //        return BadRequest("Invalid request.");
    //    }

    //    // Example of handling specific action types with pattern matching
    //    switch (request.ActionModel)
    //    {
    //        case DispatchActionModel dispatchAction when request.ActionId == 3:
    //            // Process specific logic for DispatchActionModel
    //            var response = await _mediator.Send(new Domain.Models.Commands.ProcessStockTicketWorkflowCommand(request, dispatchAction), token);
    //            return StatusCode(response.ResponseCode, response);
    //        // Add other cases as necessary
    //        default:
    //            return BadRequest("Unsupported action model type or action ID.");
    //    }
    //    // Assuming `dispatchAction` is of type DispatchActionModel, extracted from the request
    //    var command = new ProcessStockTicketWorkflowCommand<DispatchActionModel>(request);
    //    var response = await _mediator.Send(command, token);
    //    return StatusCode(response.ResponseCode, response);


    //}

    [HttpPost, Route("Process")]
    public async Task<IActionResult> Process([FromBody] ProcessWorkflowItemRequest request, CancellationToken token = default)
    {
        var response = await _mediator.Send(new Domain.Models.Commands.ProcessStockTicketWorkflowCommand(request), token);

        return StatusCode(response.ResponseCode, response);

        //if (request.ActionId == 3 && request.ActionModel is DispatchAct   ionModel dispatchActionModel)
        //{
        //    // Create a typed ProcessWorkflowItemRequest for DispatchActionModel
        //    var typedRequest = new ProcessWorkflowItemRequest<DispatchActionModel>
        //    {
        //        Id = request.Id,
        //        ActionId = request.ActionId,
        //        UserId = request.UserId,
        //        ActionModel = dispatchActionModel
        //    };

        //    // Create and send the typed command
        //    var command = new ProcessStockTicketWorkflowCommand<DispatchActionModel>(typedRequest);
        //    //var response = await _mediator.Send(command, token);

        //    //return StatusCode(response.ResponseCode, response);
        //}

    }



}