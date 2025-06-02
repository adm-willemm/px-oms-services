using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;

namespace OMS.WMS.FleetManagement.Service.Handlers.VehiclesFuel;
using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models.Response;
using MediatR;
using OMS.WMS.FleetManagement.Service.Commands.VehiclesFuel;
using OMS.WMS.FleetManagement.Service.Core.Interfaces;

public class SoftDeleteVehicleFuelHandler : IRequestHandler<SoftDeleteVehicleFuelCommand, OMSResponse>
{
    private readonly IVehicleFuelService _vehicleFuelService;
    public SoftDeleteVehicleFuelHandler(IVehicleFuelService vehicleFuelService)
    {
        _vehicleFuelService = vehicleFuelService;
    }

    public async Task<OMSResponse> Handle(SoftDeleteVehicleFuelCommand request, CancellationToken cancellationToken)
    {
        if (!await _vehicleFuelService.SoftDeleteVehicleFuel(request.vehicleFuelId, request.modifiedById))
            return OMSResponse.CustomResponse(false);

        return OMSResponse.SuccessResponse(true);
    }
}