using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Request;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.StockTicket.Service.Query;
using OMS.WMS.StockTicket.Service.Query.WorkFlow;

namespace OMS.WMS.StockTicket.API.New.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WorkflowController : Controller
    {
        private readonly IMediator _mediator;
        private readonly IConfiguration _configuration;

        public WorkflowController(
                        IMediator mediator,
                        IConfiguration configuration)
        {
            _mediator = mediator;
            _configuration = configuration;
        }

        [HttpPost, Route("GetWorkflows")]        
        public async Task<IActionResult> GetWorkflows([FromBody] GetWorkFlowsRequest request, CancellationToken token = default)        
        {
            var response = await _mediator.Send(new GetAllWorkFlowsQuery(request.Pagination, request.Filter), token);
            return StatusCode(response.ResponseCode, response);
        }

        [HttpPost, Route("CreateWorkFlow")]
        public async Task<IActionResult> CreateWorkFlow([FromBody] WorkflowDto workflow)
        {
            var response = await _mediator.Send(new CreateWorkFlowCommand(workflow));
            return StatusCode(response.ResponseCode, response);
        }

        [HttpPut, Route("UpdateWorkFlow")]
        public async Task<IActionResult> UpdateWorkFlow([FromBody] WorkflowDto workflow)
        {
            var response = await _mediator.Send(new UpdateWorkFlowCommand(workflow));
            return StatusCode(response.ResponseCode, response);
        }

        [HttpGet, Route("GetWorkFlowById/{workflowId}")]
        public async Task<IActionResult> GetWorkFlowById(Guid workflowId)
        {
            var response = await _mediator.Send(new GetWorkFlowByIdQuery(workflowId));
            return StatusCode(response.ResponseCode, response); 
        }

        [HttpDelete, Route("DeleteWorkFlow/{workflowId}")]
        public async Task<IActionResult> DeleteWorkFlow(Guid workflowId)
        {
            var response = await _mediator.Send(new DeleteWorkFlowCommand(workflowId));
            return StatusCode(response.ResponseCode, response);
        }
    }
}
