using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;

namespace OMS.WMS.FleetManagement.Service.Handlers.VehiclesAllocation;
using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models.Response;
using MediatR;
using OMS.WMS.FleetManagement.Service.Commands.Vehicles;
using OMS.WMS.FleetManagement.Service.Commands.VehiclesAllocation;
using OMS.WMS.FleetManagement.Service.Core.Interfaces;

public class UpdateVehicleAllocationHandler : IRequestHandler<UpdateVehicleAllocationCommand, OMSResponse>
{
    private readonly IVehicleAllocationService _vehicleAllocationService;
    public UpdateVehicleAllocationHandler(IVehicleAllocationService vehicleAllocationService)
    {
        _vehicleAllocationService = vehicleAllocationService;
    }

    public async Task<OMSResponse> Handle(UpdateVehicleAllocationCommand request, CancellationToken cancellationToken)
    {

        var existingVehicleAllocation = await _vehicleAllocationService.GetVehicleAllocationById(request.vehicleAllocationDto.Id);
        if (existingVehicleAllocation == null)
            return OMSResponse.CustomExistsResponse(request.vehicleAllocationDto, "Could not find existing Vehicle Allocation record to update!");

        request.vehicleAllocationDto.Created = existingVehicleAllocation.Created;
        request.vehicleAllocationDto.CreatedBy = existingVehicleAllocation.CreatedBy;


        if (!await _vehicleAllocationService.UpdateVehicleAllocation(request.vehicleAllocationDto.Adapt<VehicleAllocation>()))
            return OMSResponse.CustomResponse(false);

        return OMSResponse.SuccessResponse(request.vehicleAllocationDto);
    }
}