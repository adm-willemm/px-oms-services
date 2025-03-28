using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;

namespace OMS.WMS.FleetManagement.Service.Handlers.VehiclesFuel;
using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using MediatR;
using OMS.WMS.FleetManagement.Service.Commands.VehiclesFuel;
using OMS.WMS.FleetManagement.Service.Core.Interfaces;

public class CreateVehicleFuelHandler : IRequestHandler<CreateVehicleFuelCommand, OMSResponse>
{
    private readonly IVehicleFuelService _vehicleFuelService;
    public CreateVehicleFuelHandler(IVehicleFuelService vehicleFuelService)
    {
        _vehicleFuelService = vehicleFuelService;
    }

    public async Task<OMSResponse> Handle(CreateVehicleFuelCommand request, CancellationToken cancellationToken)
    {
        var createVehicleFuelResponse = await _vehicleFuelService.CreateVehicleFuel(request.vehicleFuelDto.Adapt<VehicleFuel>());
        if (createVehicleFuelResponse.IsNull())
            return OMSResponse.CustomResponse(false);
        return OMSResponse.CreatedResponse(createVehicleFuelResponse);
    }
}