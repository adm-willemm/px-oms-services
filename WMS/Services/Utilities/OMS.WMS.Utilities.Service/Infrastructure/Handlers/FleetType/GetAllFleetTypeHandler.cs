using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetAllFleetTypeHandler : IRequestHandler<GetAllFleetTypeQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetAllFleetTypeHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetAllFleetTypeQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetAllFleetType();
        return OMSResponse.CustomExistsResponse(response.Adapt<List<FleetTypeDto>>());
    }
}