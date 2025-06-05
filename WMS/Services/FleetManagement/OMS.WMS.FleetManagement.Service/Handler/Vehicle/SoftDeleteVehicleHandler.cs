using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;

namespace OMS.WMS.FleetManagement.Service.Handlers.Vehicles;
using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models.Response;
using MediatR;
using OMS.WMS.FleetManagement.Service.Commands.Vehicles;
using OMS.WMS.FleetManagement.Service.Core.Interfaces;

public class SoftDeleteVehicleHandler : IRequestHandler<SoftDeleteVehicleCommand, OMSResponse>
{
    private readonly IVehicleService _vehicleService;
    public SoftDeleteVehicleHandler(IVehicleService vehicleService)
    {
        _vehicleService = vehicleService;
    }

    public async Task<OMSResponse> Handle(SoftDeleteVehicleCommand request, CancellationToken cancellationToken)
    {
        if (!await _vehicleService.SoftDeleteVehicle(request.vehicleId, request.modifiedById))
            return OMSResponse.CustomResponse(false);

        return OMSResponse.SuccessResponse(true);
    }
}