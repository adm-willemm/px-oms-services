using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;

namespace OMS.WMS.FleetManagement.Service.Handlers.VehicleRepair;
using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using MediatR;
using OMS.WMS.FleetManagement.Service.Commands.VehicleRepair;
using OMS.WMS.FleetManagement.Service.Core.Interfaces;

public class CreateVehicleRepairHandler : IRequestHandler<CreateVehicleRepairCommand, OMSResponse>
{
    private readonly IVehicleRepairService _vehicleRepairService;
    public CreateVehicleRepairHandler(IVehicleRepairService vehicleRepairService)
    {
        _vehicleRepairService = vehicleRepairService;
    }

    public async Task<OMSResponse> Handle(CreateVehicleRepairCommand request, CancellationToken cancellationToken)
    {
        var createVehicleAllocationResponse = await _vehicleRepairService.CreateVehicleRepair(request.vehicleRepairDto.Adapt<VehicleRepair>());
        if (createVehicleAllocationResponse.IsNull())
            return OMSResponse.CustomResponse(false);
        return OMSResponse.CreatedResponse(createVehicleAllocationResponse);
    }
}