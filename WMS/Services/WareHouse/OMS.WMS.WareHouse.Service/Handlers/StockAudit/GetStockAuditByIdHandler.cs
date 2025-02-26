using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.WareHouse.Service.Core.Interfaces;
using OMS.WMS.WareHouse.Service.Query.StockAudits;
using OMS.WMS.WareHouse.Service.Query.Warehouses;

namespace OMS.WMS.WareHouse.Service.Handlers.StockAudits;

public class GetStockAuditByIdHandler : IRequestHandler<GetStockAuditByIdQuery, OMSResponse>
{
    private readonly IStockAuditService _stockAuditService;
    public GetStockAuditByIdHandler(IStockAuditService stockAuditService)
    {
        _stockAuditService = stockAuditService;  
    }

    public async Task<OMSResponse> Handle(GetStockAuditByIdQuery request, CancellationToken cancellationToken)
    {
        var result = await _stockAuditService.GetStockAuditById(request.StockAuditId);
            return OMSResponse.CustomExistsResponse(result);
    }
}