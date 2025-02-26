using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetStockAuditStatusByCodeHandler : IRequestHandler<GetStockAuditStatusByCodeQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetStockAuditStatusByCodeHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetStockAuditStatusByCodeQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetStockAuditStatusByCode(query.Code);
        return OMSResponse.CustomExistsResponse(response.Adapt<StockAuditStatusDto>());
    }
}