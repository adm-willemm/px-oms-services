
using Microsoft.AspNetCore.Mvc;

namespace OMS.WMS.Workflow.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApprovalController : ControllerBase
    {
        private readonly MediatR.IMediator _mediator;
        public ApprovalController(MediatR.IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet, Route("GetApprovalsForUser/{usrid}")]
        public async Task<IActionResult> GetApprovalsForUser(Guid usrid, CancellationToken token = default)
        {
            var response = await _mediator.Send(new Domain.Models.Queries.GetApprovalsForUserQuery(usrid), token);
            return StatusCode(response.ResponseCode, response);
        }
        [HttpGet, Route("GetApprovalEvidenceById/{usrid}/{aeid}")]
        public async Task<IActionResult> GetApprovalEvidenceById(Guid usrid, Guid aeid, CancellationToken token = default)
        {
            var response = await _mediator.Send(new Domain.Models.Queries.GetApprovalEvidenceByIdQuery(new Domain.Models.Requests.GetApprovalEvidenceByIdRequest { CurrentUserId = usrid, EvidenceId = aeid }), token);
            return StatusCode(response.ResponseCode, response);
        }
        [HttpPost, Route("Process")]
        public async Task<IActionResult> Process([FromBody] Domain.Models.Requests.ProcessApprovalRequest request, CancellationToken token = default)
        {
            var response = await _mediator.Send(new Domain.Models.Commands.ProcessApprovalCommand(request), token);
            return StatusCode(response.ResponseCode, response);
        }
    }
}
