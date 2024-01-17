using Azure.Core;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace OMS.WMS.Workflow.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CompanyController : ControllerBase
{
    private readonly IMediator _mediator;
    public CompanyController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet, Route("GetWorkflowActions")]
    public async Task<IActionResult> GetWorkflowActions(CancellationToken token = default)
    {
        var response = await _mediator.Send(new Domain.Models.Queries.GetWorkflowActionsQuery(), token);
        return StatusCode(response.ResponseCode, response);
    }
    [HttpGet, Route("GetWorkflowActionsForCompany/cid")]
    public async Task<IActionResult> GetWorkflowActionsForCompany(Guid cid, CancellationToken token = default)
    {
        var response = await _mediator.Send(new Domain.Models.Queries.GetWorkflowActionsForCompanyQuery(cid), token);
        return StatusCode(response.ResponseCode, response);
    }

    [HttpPost, Route("Process")]
    public async Task<IActionResult> Process([FromBody] Domain.Models.Queries.ProcessCompanyWorkflowQuery request, CancellationToken token = default)
    {
        var response = await _mediator.Send(new Domain.Models.Commands.ProcessCompanyWorkflowCommand(request.CompanyId, request.ActionId, request.UserId), token);
        return StatusCode(response.ResponseCode, response);
    }
}
