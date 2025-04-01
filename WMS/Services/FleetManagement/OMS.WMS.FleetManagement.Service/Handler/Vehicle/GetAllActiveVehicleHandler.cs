using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using Mapster;
using MediatR;
using OMS.WMS.FleetManagement.Service.Core.Interfaces;
using OMS.WMS.FleetManagement.Service.Query.Vehicles;

namespace OMS.WMS.FleetManagement.Service.Handlers.Vehicles;

public class GetAllActiveVehicleHandler : IRequestHandler<GetAllActiveVehicleQuery, OMSResponse>
{
    private readonly IVehicleService _vehicleService;
    public GetAllActiveVehicleHandler(IVehicleService vehicleService)
    {
        _vehicleService = vehicleService;  
    }

    public async Task<OMSResponse> Handle(GetAllActiveVehicleQuery request, CancellationToken cancellationToken)
    {
        var result = await _vehicleService.GetAllActiveVehicles();
            return OMSResponse.CustomExistsResponse(result);
    }
}