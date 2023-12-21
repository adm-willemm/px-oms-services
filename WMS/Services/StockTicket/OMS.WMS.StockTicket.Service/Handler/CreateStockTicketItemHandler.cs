using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using Mapster;
using MediatR;
using OMS.WMS.StockTicket.Service.Interface;
using OMS.WMS.StockTicket.Service.Query;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace OMS.WMS.StockTicket.Service.Handler
{
    public class CreateStockTicketItemHandler : IRequestHandler<Query.CreateStockTicketItemCommand, OMSResponse>
    {
        IStockTicketService _stockTicketService;
        public CreateStockTicketItemHandler(IStockTicketService stockTicketService)
        {
            _stockTicketService = stockTicketService;
        }

        public async Task<OMSResponse> Handle(CreateStockTicketItemCommand request, CancellationToken cancellationToken)
        {
            var instance = await _stockTicketService.CreateStockTicketItem(request.stockTicket.Adapt<BuildingBlocks.Domain.Entities.StockTicketItem>());           
            
            if (instance != null)
                return OMSResponse.SuccessResponse(instance);

            return OMSResponse.CustomResponse(false);            
        }
    }
}
