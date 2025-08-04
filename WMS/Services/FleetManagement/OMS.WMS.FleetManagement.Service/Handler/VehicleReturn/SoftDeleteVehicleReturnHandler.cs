using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;

namespace OMS.WMS.FleetManagement.Service.Handlers.VehiclesReturn;
using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models.Response;
using MediatR;
using OMS.WMS.FleetManagement.Service.Commands.Vehicles;
using OMS.WMS.FleetManagement.Service.Commands.VehiclesReturn;
using OMS.WMS.FleetManagement.Service.Core.Interfaces;

public class SoftDeleteVehicleReturnHandler : IRequestHandler<SoftDeleteVehicleReturnCommand, OMSResponse>
{
    private readonly IVehicleReturnService _vehicleReturnService;
    public SoftDeleteVehicleReturnHandler(IVehicleReturnService vehicleReturnService)
    {
        _vehicleReturnService = vehicleReturnService;
    }

    public async Task<OMSResponse> Handle(SoftDeleteVehicleReturnCommand request, CancellationToken cancellationToken)
    {
        if (!await _vehicleReturnService.SoftDeleteVehicleReturn(request.vehicleReturnId, request.modifiedById))
            return OMSResponse.CustomResponse(false);

        return OMSResponse.SuccessResponse(true);
    }
}