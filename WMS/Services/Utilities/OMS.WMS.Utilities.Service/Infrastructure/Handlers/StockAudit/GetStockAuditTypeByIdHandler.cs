using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetStockAuditTypeByIdHandler : IRequestHandler<GetStockAuditTypeByIdQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetStockAuditTypeByIdHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetStockAuditTypeByIdQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetStockAuditTypeById(query.Id);
        return OMSResponse.CustomExistsResponse(response.Adapt<StockAuditTypeDto>());
    }
}