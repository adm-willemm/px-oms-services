using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;

namespace OMS.WMS.FleetManagement.Service.Handlers.VehicleRepair;
using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models.Response;
using MediatR;
using OMS.WMS.FleetManagement.Service.Commands.VehicleRepair;
using OMS.WMS.FleetManagement.Service.Core.Interfaces;

public class UpdateVehicleRepairHandler : IRequestHandler<UpdateVehicleRepairCommand, OMSResponse>
{
    private readonly IVehicleRepairService _vehicleRepairService;
    public UpdateVehicleRepairHandler(IVehicleRepairService vehicleRepairService)
    {
        _vehicleRepairService = vehicleRepairService;
    }

    public async Task<OMSResponse> Handle(UpdateVehicleRepairCommand request, CancellationToken cancellationToken)
    {

        var existingVehicleRepair = await _vehicleRepairService.GetVehicleRepairById(request.vehicleRepairDto.Id);
        if (existingVehicleRepair == null)
            return OMSResponse.CustomExistsResponse(request.vehicleRepairDto, "Could not find existing Vehicle Allocation record to update!");

        request.vehicleRepairDto.Created = existingVehicleRepair.Created;
        request.vehicleRepairDto.CreatedBy = existingVehicleRepair.CreatedBy;


        if (!await _vehicleRepairService.UpdateVehicleRepair(request.vehicleRepairDto.Adapt<VehicleRepair>()))
            return OMSResponse.CustomResponse(false);

        return OMSResponse.SuccessResponse(request.vehicleRepairDto);
    }
}