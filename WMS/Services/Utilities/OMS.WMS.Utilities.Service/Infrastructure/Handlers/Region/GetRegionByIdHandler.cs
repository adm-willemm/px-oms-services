using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetRegionByIdHandler : IRequestHandler<GetRegionByIdQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetRegionByIdHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetRegionByIdQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetRegionById(query.Id);
        return OMSResponse.CustomExistsResponse(response.Adapt<RegionDto>());
    }
}