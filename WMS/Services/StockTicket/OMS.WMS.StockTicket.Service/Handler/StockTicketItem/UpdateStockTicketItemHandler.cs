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
            if (await _stockTicketService.GetStockTicketItemById(query.stockTicketItem.Id) == null)
                return OMSResponse.CustomExistsResponse(query.stockTicketItem, "Could not find a Person record to update!");

            if (await _stockTicketService.UpdateStockTicketItem(query.stockTicketItem.Adapt<BuildingBlocks.Domain.Entities.StockTicketItem>()))
                return OMSResponse.SuccessResponse(query.stockTicketItem);

            return OMSResponse.CustomResponse(false);
        }
    }
}
