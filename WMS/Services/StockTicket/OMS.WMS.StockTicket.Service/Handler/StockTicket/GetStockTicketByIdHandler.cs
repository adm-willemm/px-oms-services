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
    public class GetStockTicketByIdHandler : IRequestHandler<GetStockTicketByIdQuery, OMSResponse>
    {
        IStockTicketService _stockTicketService;
        public GetStockTicketByIdHandler(IStockTicketService companyService)
        {
            _stockTicketService = companyService;
        }

        public async Task<OMSResponse> Handle(GetStockTicketByIdQuery request, CancellationToken cancellationToken)
        {
            var data = await _stockTicketService.GetStockTicketById(request.stockTicketId);
            return OMSResponse.CustomExistsResponse(data);
        }
    }
}
