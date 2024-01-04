using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using Mapster;
using MediatR;
using OMS.WMS.StockTicket.Data;
using OMS.WMS.StockTicket.Service.Interface;
using OMS.WMS.StockTicket.Service.Query.StockTicket;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMS.WMS.StockTicket.Service.Handler.StockTicket
{
    public class UpdateStockTicketHandler : IRequestHandler<UpdateStockTicketCommand, OMSResponse>
    {
        private readonly IStockTicketService _stockTicketService;
        public UpdateStockTicketHandler(IStockTicketService stockTicketService)
        {
            _stockTicketService = stockTicketService;
        }

        public async Task<OMSResponse> Handle(UpdateStockTicketCommand query, CancellationToken cancellationToken)
        {
            if (await _stockTicketService.GetStockTicketById(query.stockTicket.Id) == null)
                return OMSResponse.CustomExistsResponse(query.stockTicket, "Could not find a Stock Ticket record to update!");

            if (await _stockTicketService.UpdateStockTicket(query.stockTicket.Adapt<BuildingBlocks.Domain.Entities.StockTicket>()))
                return OMSResponse.SuccessResponse(query.stockTicket);

            return OMSResponse.CustomResponse(false);
        }
    }
}
