using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using Mapster;
using MediatR;
using OMS.WMS.FleetManagement.Service.Core.Interfaces;
using OMS.WMS.FleetManagement.Service.Query.VehiclesReturn;

namespace OMS.WMS.FleetManagement.Service.Handlers.VehiclesReturn;

public class GetVehicleReturnByIdHandler : IRequestHandler<GetVehicleReturnByIdQuery, OMSResponse>
{
    private readonly IVehicleReturnService _vehicleReturnService;
    public GetVehicleReturnByIdHandler(IVehicleReturnService vehicleReturnService)
    {
        _vehicleReturnService = vehicleReturnService;  
    }

    public async Task<OMSResponse> Handle(GetVehicleReturnByIdQuery request, CancellationToken cancellationToken)
    {
        var result = await _vehicleReturnService.GetVehicleReturnById(request.vehicleReturnId);
            return OMSResponse.CustomExistsResponse(result);
    }
}
