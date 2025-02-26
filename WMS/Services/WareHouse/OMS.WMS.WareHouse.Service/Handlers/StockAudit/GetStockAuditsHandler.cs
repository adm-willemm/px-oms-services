using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Warehouse.Data.Models.Responses.Warehouses;
using OMS.WMS.WareHouse.Service.Core.Interfaces;
using OMS.WMS.WareHouse.Service.Query.StockAudits;
using OMS.WMS.WareHouse.Service.Query.Warehouses;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace OMS.WMS.WareHouse.Service.Handlers.Warehouses;

public class GetStockAuditsHandler : IRequestHandler<GetAllStockAuditsQuery, OMSResponse>
{
    private readonly IStockAuditService _stockAuditService;
    public GetStockAuditsHandler(IStockAuditService stockAuditService)
    {
        _stockAuditService = stockAuditService;
    }

    public async Task<OMSResponse> Handle(GetAllStockAuditsQuery request, CancellationToken cancellationToken)
    {
        var data = await _stockAuditService.GetAllStockAudits(request.pagination, request.filter);
        return OMSResponse.CustomExistsResponse(
                    new
                    {
                        Data = data.EntityData,
                        CurrentPage = request.pagination.Page,
                        PageSize = request.pagination.PageSize,
                        OrderBy = request.pagination.SortBy,
                        TotalPages = (int)Math.Ceiling(data.TotalCount / (double)request.pagination.PageSize)
                    });
    }
}