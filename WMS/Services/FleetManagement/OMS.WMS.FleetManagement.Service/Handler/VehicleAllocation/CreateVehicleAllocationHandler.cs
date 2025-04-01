using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;

namespace OMS.WMS.FleetManagement.Service.Handlers.VehiclesAllocation;
using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using MediatR;
using OMS.WMS.FleetManagement.Service.Commands.VehiclesAllocation;
using OMS.WMS.FleetManagement.Service.Core.Interfaces;

public class CreateVehicleAllocationHandler : IRequestHandler<CreateVehicleAllocationCommand, OMSResponse>
{
    private readonly IVehicleAllocationService _vehicleAllocationService;
    public CreateVehicleAllocationHandler(IVehicleAllocationService vehicleAllocationService)
    {
        _vehicleAllocationService = vehicleAllocationService;
    }

    public async Task<OMSResponse> Handle(CreateVehicleAllocationCommand request, CancellationToken cancellationToken)
    {
        var createVehicleAllocationResponse = await _vehicleAllocationService.CreateVehicleAllocation(request.vehicleAllocationDto.Adapt<VehicleAllocation>());
        if (createVehicleAllocationResponse.IsNull())
            return OMSResponse.CustomResponse(false);
        return OMSResponse.CreatedResponse(createVehicleAllocationResponse);
    }
}