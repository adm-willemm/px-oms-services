using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;
using MediatR;
using OMS.WMS.StockTicket.Data;
using OMS.WMS.StockTicket.Service.Interface;
using OMS.WMS.StockTicket.Service.Query.StockTicketItem;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMS.WMS.StockTicket.Service.Handler.StockTicketItem
{
    public class DeleteStockTicketItemHandler : IRequestHandler<DeleteStockTicketItemCommand, OMSResponse>
    {
        private readonly IStockTicketService _stockTicketService;
        public DeleteStockTicketItemHandler(IStockTicketService stockTicketService)
        {
            _stockTicketService = stockTicketService;
        }

        public async Task<OMSResponse> Handle(DeleteStockTicketItemCommand query, CancellationToken cancellationToken)
        {
            var instance = await _stockTicketService.GetStockTicketItemById(query.stockTicketItemId);

            if (instance.IsNull())
                return OMSResponse.CustomExistsResponse(query, "Could not find a Stock Ticket Item record to delete!");


            var stockTicket = await _stockTicketService.GetStockTicketById(instance.StockTicketId);

            if (stockTicket.IsNull())
                return OMSResponse.CustomExistsResponse(query, "Could not find a Stock Ticket Linked to Item record to delete!");

            if (stockTicket.StockTicketStatusId != 1) //New
                return OMSResponse.CustomResponse(false, query, "Stock Ticket status needs to be New");

            var result = await _stockTicketService.DeleteStockTicketItemAsync(instance.Id);

            return OMSResponse.CustomResponse(result);
        }
    }
}
