using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetAllActivePrimaryRegionHandler : IRequestHandler<GetAllActivePrimaryRegionQuery, OMSResponse>
{
    private readonly IRegionService _regionService;
    public GetAllActivePrimaryRegionHandler(IRegionService regionService)
    {
        _regionService = regionService;
    }

    public async Task<OMSResponse> Handle(GetAllActivePrimaryRegionQuery query, CancellationToken cancellationToken)
    {
        var response = await _regionService.GetAllActivePrimaryRegions();
        return OMSResponse.CustomExistsResponse(response.Adapt<List<RegionDto>>());
    }
}