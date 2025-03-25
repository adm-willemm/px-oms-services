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
    public class GetAllStockTicketItemsHandler : IRequestHandler<GetAllStockTicketItemsQuery, OMSResponse>
    {
        IStockTicketService _stockTicketService;
        public GetAllStockTicketItemsHandler(IStockTicketService companyService)
        {
            _stockTicketService = companyService;
        }

        public async Task<OMSResponse> Handle(GetAllStockTicketItemsQuery request, CancellationToken cancellationToken)
        {
            var data = await _stockTicketService.GetAllStockTicketItems(request.stockTicketId);
            return OMSResponse.CustomExistsResponse(data);
        }
    }
}
