using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Query.General;

namespace OMS.WMS.Company.Service.Handler.Regions;

public class GetRegionsHandler : IRequestHandler<GetRegionsQuery, OMSResponse>
{
    private readonly IRegionService _regionService;
    public GetRegionsHandler(IRegionService regionService)
    {
        _regionService = regionService;
    }
    public async Task<OMSResponse> Handle(GetRegionsQuery request, CancellationToken cancellationToken)
    {
        var response = await _regionService.GetRegions();
        return OMSResponse.CustomExistsResponse(response.ReformedJson().Adapt<List<RegionDto>>());
    }
}