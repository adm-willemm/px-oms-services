using MediatR;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.Address.Data.Requests;

namespace OMS.WMS.Address.Api.Controllers
{
    public class AddressController : Controller
    {

        private readonly IMediator _mediator;
        private readonly IConfiguration _configuration;
        public AddressController(
                    IMediator mediator,
                    IConfiguration configuration)
        {
            _mediator = mediator;
            _configuration = configuration;
        }

        [HttpPost, Route("GetAddresses")]
        public async Task<IActionResult> GetAddresses([FromBody] GetAddressRequest request, CancellationToken token = default)
        {
            var response = await _mediator.Send(new GetAddressRequest(request.Pagination, request.Filter), token);
            return StatusCode(response.ResponseCode, response);
        }


    }
}
