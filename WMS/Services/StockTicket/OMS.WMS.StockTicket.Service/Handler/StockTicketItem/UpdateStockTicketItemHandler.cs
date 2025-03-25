using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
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
    public class UpdateStockTicketItemHandler : IRequestHandler<UpdateStockTicketItemCommand, OMSResponse>
    {
        private readonly IStockTicketService _stockTicketService;
        public UpdateStockTicketItemHandler(IStockTicketService stockTicketService)
        {
            _stockTicketService = stockTicketService;
        }

        public async Task<OMSResponse> Handle(UpdateStockTicketItemCommand query, CancellationToken cancellationToken)
        {
            var existingStockTicketItem = await _stockTicketService.GetStockTicketItemById(query.stockTicketItem.Id);
            if (existingStockTicketItem == null)
                return OMSResponse.CustomExistsResponse(query.stockTicketItem, "Could not find a Stock Ticket Item record to update!");

            query.stockTicketItem.Created = existingStockTicketItem.Created;
            query.stockTicketItem.CreatedBy = existingStockTicketItem.CreatedBy;

            if (await _stockTicketService.UpdateStockTicketItem(query.stockTicketItem.Adapt<BuildingBlocks.Domain.Entities.StockTicketItem>()))
                return OMSResponse.SuccessResponse(query.stockTicketItem);

            return OMSResponse.CustomResponse(false);
        }
    }
}
