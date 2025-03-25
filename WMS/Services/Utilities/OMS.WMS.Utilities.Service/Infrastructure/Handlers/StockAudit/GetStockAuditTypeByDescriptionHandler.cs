using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetStockAuditTypeByDescriptionHandler : IRequestHandler<GetStockAuditTypeByDescriptionQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetStockAuditTypeByDescriptionHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetStockAuditTypeByDescriptionQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetStockAuditTypeByDescription(query.Description);
        return OMSResponse.CustomExistsResponse(response.Adapt<StockAuditTypeDto>());
    }
}