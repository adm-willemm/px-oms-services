using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetAllStoreTypeHandler : IRequestHandler<GetAllStoreTypeQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetAllStoreTypeHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetAllStoreTypeQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetAllStoreType();
        return OMSResponse.CustomExistsResponse(response.Adapt<List<StoreTypeDto>>());
    }
}