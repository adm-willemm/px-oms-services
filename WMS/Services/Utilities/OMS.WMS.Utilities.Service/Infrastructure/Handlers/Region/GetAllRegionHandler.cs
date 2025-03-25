using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetAllRegionHandler : IRequestHandler<GetAllRegionQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetAllRegionHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetAllRegionQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetAllRegion();
        return OMSResponse.CustomExistsResponse(response.Adapt<List<RegionDto>>());
    }
}