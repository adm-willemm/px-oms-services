using Azure;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.Email.Data;
using OMS.WMS.Email.Service.Command;

namespace OMS.WMS.Email.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmailController : ControllerBase
    {
        private readonly IMediator _mediator;
        public EmailController(IMediator mediator) => _mediator = mediator;        

        [HttpPost, Route("SendBulkEmail")]
        public async Task<IActionResult> SendBulkEmail([FromBody] EmailModel email)
        {
            var response = await _mediator.Send(new SendBulkEmailCommand(email));
            return StatusCode(response.ResponseCode, response);
        }

        [HttpPost, Route("SendEmail")]
        public async Task<IActionResult> SendEmail([FromBody] SingleEmailModel email)
        {
            var response = await _mediator.Send(new SendEmailCommand(email));            
            return StatusCode(response.ResponseCode, response);
        }
    }
}
