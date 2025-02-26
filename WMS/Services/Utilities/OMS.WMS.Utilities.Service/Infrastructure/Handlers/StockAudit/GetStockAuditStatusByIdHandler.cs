using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetStockAuditStatusByIdHandler : IRequestHandler<GetStockAuditStatusByIdQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetStockAuditStatusByIdHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetStockAuditStatusByIdQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetStockAuditStatusById(query.Id);
        return OMSResponse.CustomExistsResponse(response.Adapt<StockAuditStatusDto>());
    }
}