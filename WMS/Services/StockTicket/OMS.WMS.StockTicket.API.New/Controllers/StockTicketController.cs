using BuildingBlocks.Domain.Models.Request;
using BuildingBlocks.Domain.Models.Response;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.StockTicket.Service.Query;

namespace OMS.WMS.StockTicket.API.New.Controllers
{
    public class StockTicketController : Controller
    {
        private readonly IMediator _mediator;
        private readonly IConfiguration _configuration;

        public StockTicketController(
                        IMediator mediator,
                        IConfiguration configuration)
        {
            _mediator = mediator;
            _configuration = configuration;
        }
        

        [HttpPost, Route("GetPersons")]
        public async Task<IActionResult> GetStockTickets([FromBody] GetStockTicketsRequest request, CancellationToken token = default)
        {
            var response = await _mediator.Send(new GetAllStockTicketsQuery(request.Pagination, request.Filter), token);
            return StatusCode(response.ResponseCode, response);
        }

    }
}
