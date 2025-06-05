using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetVehicleStatusByIdHandler : IRequestHandler<GetVehicleStatusByIdQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetVehicleStatusByIdHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetVehicleStatusByIdQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetVehicleStatusById(query.Id);
        return OMSResponse.CustomExistsResponse(response.Adapt<VehicleStatusDto>());
    }
}