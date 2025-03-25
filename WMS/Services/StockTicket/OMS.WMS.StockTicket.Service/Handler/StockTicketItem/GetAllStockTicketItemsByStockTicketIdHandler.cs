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
    public class GetAllStockTicketItemsByStockTicketIdHandler : IRequestHandler<GetAllStockTicketItemsByStockTicketIdQuery, OMSResponse>
    {
        IStockTicketService _stockTicketService;
        public GetAllStockTicketItemsByStockTicketIdHandler(IStockTicketService companyService)
        {
            _stockTicketService = companyService;
        }

        public async Task<OMSResponse> Handle(GetAllStockTicketItemsByStockTicketIdQuery query, CancellationToken cancellationToken)
        {
            var data = await _stockTicketService.GetAllStockTicketItemsAsync(query.stockTicketId, query.pagination, query.Filter, cancellationToken);
            var result = data.EntityData;

            return OMSResponse.CustomExistsResponse(
                        new
                        {
                            Data = result,
                            CurrentPage = query.pagination.Page,
                            PageSize = query.pagination.PageSize,
                            OrderBy = query.pagination.SortBy,
                            TotalPages = (int)Math.Ceiling(data.TotalCount / (double)query.pagination.PageSize)
                        });
        }
    }
}
