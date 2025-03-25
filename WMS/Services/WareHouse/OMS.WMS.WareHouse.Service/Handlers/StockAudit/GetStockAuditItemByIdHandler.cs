using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.WareHouse.Service.Core.Interfaces;
using OMS.WMS.WareHouse.Service.Query.StockAudits;
using OMS.WMS.WareHouse.Service.Query.Warehouses;

namespace OMS.WMS.WareHouse.Service.Handlers.StockAudits;

public class GetStockAuditItemByIdHandler : IRequestHandler<GetStockAuditItemByIdQuery, OMSResponse>
{
    private readonly IStockAuditService _stockAuditService;
    public GetStockAuditItemByIdHandler(IStockAuditService stockAuditService)
    {
        _stockAuditService = stockAuditService;  
    }

    public async Task<OMSResponse> Handle(GetStockAuditItemByIdQuery request, CancellationToken cancellationToken)
    {
        var result = await _stockAuditService.GetStockAuditItemById(request.StockAuditItemId);
            return OMSResponse.CustomExistsResponse(result);
    }
}