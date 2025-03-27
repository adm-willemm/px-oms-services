using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetAllActiveVehicleStatusHandler : IRequestHandler<GetAllActiveVehicleStatusQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetAllActiveVehicleStatusHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetAllActiveVehicleStatusQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetAllActiveVehicleStatus();
        return OMSResponse.CustomExistsResponse(response.Adapt<List<VehicleStatusDto>>());
    }
}