using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using BuildingBlocks.Infrastructure.ExtensionsManager;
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
    public class DeleteStockTicketHandler : IRequestHandler<DeleteStockTicketCommand, OMSResponse>
    {
        private readonly IStockTicketService _stockTicketService;
        public DeleteStockTicketHandler(IStockTicketService stockTicketService)
        {
            _stockTicketService = stockTicketService;
        }

        public async Task<OMSResponse> Handle(DeleteStockTicketCommand query, CancellationToken cancellationToken)
        {
            var instance = await _stockTicketService.GetStockTicketById(query.stockTicketId);

            if (instance.IsNull())
                return OMSResponse.CustomExistsResponse(query, "Could not find a Person record to delete!");


            instance.IsDeleted = true;
            var result = await _stockTicketService.UpdateStockTicket(instance);

            return OMSResponse.CustomResponse(result);
        }
    }
}
