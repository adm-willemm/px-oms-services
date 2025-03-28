using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using Mapster;
using MediatR;
using OMS.WMS.FleetManagement.Service.Core.Interfaces;
using OMS.WMS.FleetManagement.Service.Query.Vehicles;

namespace OMS.WMS.FleetManagement.Service.Handlers.Vehicles;

public class GetVehicleByIdHandler : IRequestHandler<GetVehicleByIdQuery, OMSResponse>
{
    private readonly IVehicleService _vehicleService;
    public GetVehicleByIdHandler(IVehicleService vehicleService)
    {
        _vehicleService = vehicleService;  
    }

    public async Task<OMSResponse> Handle(GetVehicleByIdQuery request, CancellationToken cancellationToken)
    {
        var result = await _vehicleService.GetVehicleById(request.vehicleId);
            return OMSResponse.CustomExistsResponse(result);
    }
}