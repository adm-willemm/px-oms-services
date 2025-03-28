using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using Mapster;
using MediatR;
using OMS.WMS.FleetManagement.Service.Core.Interfaces;
using OMS.WMS.FleetManagement.Service.Query.VehiclesFuel;

namespace OMS.WMS.FleetManagement.Service.Handlers.VehiclesFuel;

public class GetVehicleFuelByIdHandler : IRequestHandler<GetVehicleFuelByIdQuery, OMSResponse>
{
    private readonly IVehicleFuelService _vehicleFuelService;
    public GetVehicleFuelByIdHandler(IVehicleFuelService vehicleFuelService)
    {
        _vehicleFuelService = vehicleFuelService;  
    }

    public async Task<OMSResponse> Handle(GetVehicleFuelByIdQuery request, CancellationToken cancellationToken)
    {
        var result = await _vehicleFuelService.GetVehicleFuelById(request.vehicleFuelId);
            return OMSResponse.CustomExistsResponse(result);
    }
}