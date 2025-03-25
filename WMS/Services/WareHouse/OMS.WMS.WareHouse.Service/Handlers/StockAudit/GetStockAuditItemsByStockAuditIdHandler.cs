using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.WareHouse.Service.Core.Interfaces;
using OMS.WMS.WareHouse.Service.Query.StockAudits;
using OMS.WMS.WareHouse.Service.Query.Warehouses;

namespace OMS.WMS.WareHouse.Service.Handlers.StockAudits;

public class GetStockAuditItemsByStockAuditIdHandler : IRequestHandler<GetStockAuditItemsByStockAuditIdQuery, OMSResponse>
{
    private readonly IStockAuditService _stockAuditService;
    public GetStockAuditItemsByStockAuditIdHandler(IStockAuditService stockAuditService)
    {
        _stockAuditService = stockAuditService;  
    }

    public async Task<OMSResponse> Handle(GetStockAuditItemsByStockAuditIdQuery request, CancellationToken cancellationToken)
    {
        var results = await _stockAuditService.GetStockAuditItemsByStockAuditId(request.StockAuditId);
            return OMSResponse.CustomExistsResponse(results);
    }
}