using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;

namespace OMS.WMS.FleetManagement.Service.Handlers.VehicleRepair;
using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models.Response;
using MediatR;
using OMS.WMS.FleetManagement.Service.Commands.VehicleRepair;
using OMS.WMS.FleetManagement.Service.Core.Interfaces;

public class SoftDeleteVehicleRepairHandler : IRequestHandler<SoftDeleteVehicleRepairCommand, OMSResponse>
{
    private readonly IVehicleRepairService _vehicleRepairService;
    public SoftDeleteVehicleRepairHandler(IVehicleRepairService vehicleRepairService)
    {
        _vehicleRepairService = vehicleRepairService;
    }

    public async Task<OMSResponse> Handle(SoftDeleteVehicleRepairCommand request, CancellationToken cancellationToken)
    {
        if (!await _vehicleRepairService.SoftDeleteVehicleRepair(request.vehicleRepairId, request.modifiedById))
            return OMSResponse.CustomResponse(false);

        return OMSResponse.SuccessResponse(true);
    }
}