using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using Mapster;
using MediatR;
using OMS.WMS.StockTicket.Service.Interface;
using OMS.WMS.StockTicket.Service.Query.StockTicketItem;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace OMS.WMS.StockTicket.Service.Handler.StockTicketItem
{
    public class GetStockTicketItemStatusesHandler : IRequestHandler<GetStockTicketItemStatusesQuery, OMSResponse>
    {
        IStockTicketService _stockTicketService;
        public GetStockTicketItemStatusesHandler(IStockTicketService stockTicketService)
        {
            _stockTicketService = stockTicketService;
        }

        public async Task<OMSResponse> Handle(GetStockTicketItemStatusesQuery request, CancellationToken cancellationToken)
        {
            var response = await _stockTicketService.GetStockTicketItemStatuses();
            var data = response?.Adapt<List<StockTicketItemStatusDto>>();
            return OMSResponse.CustomExistsResponse(data);
        }
    }
}
