using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetAllVehicleStatusHandler : IRequestHandler<GetAllVehicleStatusQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetAllVehicleStatusHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetAllVehicleStatusQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetAllVehicleStatus();
        return OMSResponse.CustomExistsResponse(response.Adapt<List<VehicleStatusDto>>());
    }
}