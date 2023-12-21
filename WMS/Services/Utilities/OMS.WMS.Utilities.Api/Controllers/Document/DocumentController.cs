using MediatR;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.Utilities.Service.Query;

namespace OMS.WMS.Utilities.Api.Controllers.Document
{
    public class DocumentController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IConfiguration _configuration;
        public DocumentController(
                    IMediator mediator,
                    IConfiguration configuration)
        {
            _mediator = mediator;
            _configuration = configuration;
        }

        [HttpGet, Route("GetDocumentsByRefNo/{referenceNo}")]
        public async Task<IActionResult> GetDocumentsByRefNo(Guid referenceNo)
        {
            var response = await _mediator.Send(new GetDocumentsByRefNoQuery(referenceNo));
            return StatusCode(response.ResponseCode, response);
        }
    }
}
