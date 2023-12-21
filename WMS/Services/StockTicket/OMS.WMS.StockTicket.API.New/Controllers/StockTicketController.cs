using Azure.Core;
using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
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
        

        [HttpPost, Route("GetStockTickets")]
        public async Task<IActionResult> GetStockTickets([FromBody] GetStockTicketsRequest request, CancellationToken token = default)
        {
            var response = await _mediator.Send(new GetAllStockTicketsQuery(request.Pagination, request.Filter), token);
            return StatusCode(response.ResponseCode, response);
        }

        [HttpPost, Route("CreateStockTicket")]
        public async Task<IActionResult> CreateStockTicket([FromBody] StockTicketDto stockTicket)
        {
            var response = await _mediator.Send(new CreateStockTicketCommand(stockTicket));
            return StatusCode(response.ResponseCode, response);
        }

        [HttpPut, Route("UpdateStockTicket")]
        public async Task<IActionResult> UpdateStockTicket([FromBody] StockTicketDto stockTicket)
        {
            var response = await _mediator.Send(new UpdateStockTicketCommand(stockTicket));
            return StatusCode(response.ResponseCode, response);
        }

        [HttpGet, Route("GetStockTicketById/{stockTicketId}")]
        public async Task<IActionResult> GetStockTicketByIdQuery(Guid stockTicketId)
        {
            var response = await _mediator.Send(new GetStockTicketByIdQuery(stockTicketId));
            return StatusCode(response.ResponseCode, response);
        }

        [HttpPost, Route("CreateStockTicketItem")]
        public async Task<IActionResult> CreateStockTicketItem([FromBody]StockTicketItemDto stockTicketItem)
        {
            var response = await _mediator.Send(new CreateStockTicketItemCommand(stockTicketItem));
            return StatusCode(response.ResponseCode, response);
        }        

    }
}
