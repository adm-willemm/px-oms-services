using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetAllStockAuditTypeHandler : IRequestHandler<GetAllStockAuditTypeQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetAllStockAuditTypeHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetAllStockAuditTypeQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetAllStockAuditType();
        return OMSResponse.CustomExistsResponse(response.Adapt<List<StockAuditTypeDto>>());
    }
}