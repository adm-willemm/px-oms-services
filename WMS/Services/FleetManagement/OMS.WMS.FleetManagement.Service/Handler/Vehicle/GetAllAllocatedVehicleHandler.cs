using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using Mapster;
using MediatR;
using OMS.WMS.FleetManagement.Service.Core.Interfaces;
using OMS.WMS.FleetManagement.Service.Query.Vehicles;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetAllAllocatedVehicleHandler : IRequestHandler<GetAllAllocatedVehicleQuery, OMSResponse>
{
    private readonly IVehicleService _vehicleService;
    public GetAllAllocatedVehicleHandler(IVehicleService vehicleService)
    {
        _vehicleService = vehicleService;
    }

    public async Task<OMSResponse> Handle(GetAllAllocatedVehicleQuery query, CancellationToken cancellationToken)
    {
        var response = await _vehicleService.GetAllAllocatedVehicles();
        return OMSResponse.CustomExistsResponse(response);
    }
}