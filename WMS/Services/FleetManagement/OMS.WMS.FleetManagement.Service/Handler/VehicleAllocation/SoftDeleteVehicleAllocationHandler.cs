using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;

namespace OMS.WMS.FleetManagement.Service.Handlers.VehiclesAllocation;
using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models.Response;
using MediatR;
using OMS.WMS.FleetManagement.Service.Commands.Vehicles;
using OMS.WMS.FleetManagement.Service.Commands.VehiclesAllocation;
using OMS.WMS.FleetManagement.Service.Core.Interfaces;

public class SoftDeleteVehicleAllocationHandler : IRequestHandler<SoftDeleteVehicleAllocationCommand, OMSResponse>
{
    private readonly IVehicleAllocationService _vehicleAllocationService;
    public SoftDeleteVehicleAllocationHandler(IVehicleAllocationService vehicleAllocationService)
    {
        _vehicleAllocationService = vehicleAllocationService;
    }

    public async Task<OMSResponse> Handle(SoftDeleteVehicleAllocationCommand request, CancellationToken cancellationToken)
    {
        if (!await _vehicleAllocationService.SoftDeleteVehicleAllocation(request.vehicleAllocationId, request.modifiedById))
            return OMSResponse.CustomResponse(false);

        return OMSResponse.SuccessResponse(true);
    }
}