using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetAllActiveFleetTypeHandler : IRequestHandler<GetAllActiveFleetTypeQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetAllActiveFleetTypeHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetAllActiveFleetTypeQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetAllActiveFleetType();
        return OMSResponse.CustomExistsResponse(response.Adapt<List<FleetTypeDto>>());
    }
}