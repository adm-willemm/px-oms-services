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
                return OMSResponse.CustomExistsResponse(query, "Could not find a Person record to delete!");


            instance.IsDeleted = true;
            var result = await _stockTicketService.UpdateStockTicketItem(instance);

            return OMSResponse.CustomResponse(result);
        }
    }
}
