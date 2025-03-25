using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetStockAuditTypeByCodeHandler : IRequestHandler<GetStockAuditTypeByCodeQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetStockAuditTypeByCodeHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetStockAuditTypeByCodeQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetStockAuditTypeByCode(query.Code);
        return OMSResponse.CustomExistsResponse(response.Adapt<StockAuditTypeDto>());
    }
}