using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetAllStockAuditStatusHandler : IRequestHandler<GetAllStockAuditStatusQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetAllStockAuditStatusHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetAllStockAuditStatusQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetAllStockAuditStatus();
        return OMSResponse.CustomExistsResponse(response.Adapt<List<StockAuditStatusDto>>());
    }
}