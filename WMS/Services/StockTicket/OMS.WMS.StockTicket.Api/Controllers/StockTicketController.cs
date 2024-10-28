using Azure;
using Azure.Core;
using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Request;
using BuildingBlocks.Domain.Models.Response;
using BuildingBlocks.Infrastructure;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.StockTicket.Service.Query;
using OMS.WMS.StockTicket.Service.Query.StockTicket;
using OMS.WMS.StockTicket.Service.Query.StockTicketItem;

namespace OMS.WMS.StockTicket.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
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
        public async Task<IActionResult> GetStockTicketById(Guid stockTicketId)
        {
            var response = await _mediator.Send(new GetStockTicketByIdQuery(stockTicketId));
            return StatusCode(response.ResponseCode, response);
        }

        [HttpDelete, Route("DeleteStockTicket/{stockTicketId}")]
        public async Task<IActionResult> DeleteStockTicket(Guid stockTicketItemId)
        {
            var response = await _mediator.Send(new DeleteStockTicketCommand(stockTicketItemId));
            return StatusCode(response.ResponseCode, response);
        }

        [HttpGet, Route("GetStockTicketByJobCardId/{jobCardId}")]
        public async Task<IActionResult> GetStockTicketByJobCardId(Guid jobCardId)
        {            
            var response = await _mediator.Send(new GetStockTicketByJobCardIdQuery(jobCardId));
            return StatusCode(response.ResponseCode, response);
        }

        [HttpGet, Route("GetStockTicketTypes")]
        public async Task<IActionResult> GetStockTicketTypes()
        {
            var response = await _mediator.Send(new GetAllStockTicketTypesQuery());
            return StatusCode(response.ResponseCode, response);
        }

        [HttpGet, Route("GetStockTicketStatuses")]
        public async Task<IActionResult> GetStockTicketStatuses()
        {
            var response = await _mediator.Send(new GetAllStockTicketStatusesQuery());
            return StatusCode(response.ResponseCode, response);
        }

        [HttpGet, Route("GetTotalOfAssignedStockTicketsToFAFromOrToWarehouseByWarehouseId/{id}")]
        public async Task<IActionResult> GetTotalOfAssignedStockTicketsToFAFromOrToWarehouseByWarehouseId(Guid id)
        {
            var response = await _mediator.Send(new GetTotalOfAssignedStockTicketsToFAFromOrToWarehouseByWarehouseIdQuery(id));
            return StatusCode(response.ResponseCode, response);
        }
    }
}
