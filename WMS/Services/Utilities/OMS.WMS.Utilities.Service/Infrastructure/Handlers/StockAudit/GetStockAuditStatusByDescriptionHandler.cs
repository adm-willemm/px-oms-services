using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetStockAuditStatusByDescriptionHandler : IRequestHandler<GetStockAuditStatusByDescriptionQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetStockAuditStatusByDescriptionHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetStockAuditStatusByDescriptionQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetStockAuditStatusByDescription(query.Description);
        return OMSResponse.CustomExistsResponse(response.Adapt<StockAuditStatusDto>());
    }
}