using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetAllActiveRegionHandler : IRequestHandler<GetAllActiveRegionQuery, OMSResponse>
{
    private readonly IRegionService _regionService;
    public GetAllActiveRegionHandler(IRegionService regionService)
    {
        _regionService = regionService;
    }

    public async Task<OMSResponse> Handle(GetAllActiveRegionQuery query, CancellationToken cancellationToken)
    {
        var response = await _regionService.GetAllActiveRegions();
        return OMSResponse.CustomExistsResponse(response.Adapt<List<RegionDto>>());
    }
}