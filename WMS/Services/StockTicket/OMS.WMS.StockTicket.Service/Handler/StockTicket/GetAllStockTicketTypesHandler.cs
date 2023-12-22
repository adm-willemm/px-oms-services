using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using Mapster;
using MediatR;
using OMS.WMS.StockTicket.Service.Interface;
using OMS.WMS.StockTicket.Service.Query.StockTicket;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace OMS.WMS.StockTicket.Service.Handler.StockTicket
{
    public class GetAllStockTicketTypesHandler : IRequestHandler<GetAllStockTicketTypesQuery, OMSResponse>
    {
        IStockTicketService _stockTicketService;
        public GetAllStockTicketTypesHandler(IStockTicketService stockTicketService)
        {
            _stockTicketService = stockTicketService;
        }

        public async Task<OMSResponse> Handle(GetAllStockTicketTypesQuery request, CancellationToken cancellationToken)
        {
            var response = await _stockTicketService.GetStockTicketItemStatuses();
            var data = response?.Adapt<List<StockTicketTypeDto>>();
            return OMSResponse.CustomExistsResponse(data);
        }
    }
}
