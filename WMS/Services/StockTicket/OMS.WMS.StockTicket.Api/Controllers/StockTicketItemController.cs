using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.StockTicket.Data.Models.Requests;
using OMS.WMS.StockTicket.Service.Query;
using OMS.WMS.StockTicket.Service.Query.StockTicketItem;

namespace OMS.WMS.StockTicket.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StockTicketItemController : Controller
    {
        private readonly IMediator _mediator;
        private readonly IConfiguration _configuration;

        public StockTicketItemController(
                        IMediator mediator,
                        IConfiguration configuration)
        {
            _mediator = mediator;
            _configuration = configuration;
        }

        [HttpPost, Route("CreateStockTicketItem")]
        public async Task<IActionResult> CreateStockTicketItem([FromBody] StockTicketItemDto stockTicketItem)
        {
            var response = await _mediator.Send(new CreateStockTicketItemCommand(stockTicketItem));
            return StatusCode(response.ResponseCode, response);
        }

        [HttpGet, Route("GetAllStockTicketItems/{stockTicketId}")]
        public async Task<IActionResult> GetAllStockTicketItems(Guid stockTicketId)
        {
            var response = await _mediator.Send(new GetAllStockTicketItemsQuery(stockTicketId));
            return StatusCode(response.ResponseCode, response);
        }

        [HttpPost, Route("GetAllStockTicketItemsByStockTicketId/{stockTicketId}")]
        public async Task<IActionResult> GetAllStockTicketItemsByStockTicketId(Guid stockTicketId, [FromBody] GetStockTicketItemsRequest request, CancellationToken token = default)
        {
            try
            {
                var response = await _mediator.Send(new GetAllStockTicketItemsByStockTicketIdQuery(stockTicketId, request.Pagination, request.Filter), token);

                return StatusCode(response.ResponseCode, response);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        [HttpGet, Route("GetStockTicketItemById/{stockTicketItemId}")]
        public async Task<IActionResult> GetStockTicketItemById(Guid stockTicketItemId)
        {
            var response = await _mediator.Send(new GetStockTicketItemByIdQuery(stockTicketItemId));
            return StatusCode(response.ResponseCode, response);
        }

        [HttpDelete, Route("DeleteStockTicketItem/{stockTicketItemId}")]
        public async Task<IActionResult> DeleteStockTicketItem(Guid stockTicketItemId)
        {
            var response = await _mediator.Send(new DeleteStockTicketItemCommand(stockTicketItemId));
            return StatusCode(response.ResponseCode, response);
        }

        [HttpPut, Route("UpdateStockTicketItem")]
        public async Task<IActionResult> UpdateStockTicketItem(StockTicketItemDto stockTicketItemId)
        {
            var response = await _mediator.Send(new UpdateStockTicketItemCommand(stockTicketItemId));
            return StatusCode(response.ResponseCode, response);
        }

        [HttpGet, Route("GetStockTicketItemStatuses")]
        public async Task<IActionResult> GetStockTicketItemStatuses()
        {
            var response = await _mediator.Send(new GetStockTicketItemStatusesQuery());
            return StatusCode(response.ResponseCode, response);
        }
    }
}
