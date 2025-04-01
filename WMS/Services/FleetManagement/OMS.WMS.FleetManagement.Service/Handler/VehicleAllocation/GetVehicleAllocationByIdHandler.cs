using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using Mapster;
using MediatR;
using OMS.WMS.FleetManagement.Service.Core.Interfaces;
using OMS.WMS.FleetManagement.Service.Query.VehiclesAllocation;

namespace OMS.WMS.FleetManagement.Service.Handlers.VehiclesAllocation;

public class GetVehicleAllocationByIdHandler : IRequestHandler<GetVehicleAllocationByIdQuery, OMSResponse>
{
    private readonly IVehicleAllocationService _vehicleAllocationService;
    public GetVehicleAllocationByIdHandler(IVehicleAllocationService vehicleAllocationService)
    {
        _vehicleAllocationService = vehicleAllocationService;  
    }

    public async Task<OMSResponse> Handle(GetVehicleAllocationByIdQuery request, CancellationToken cancellationToken)
    {
        var result = await _vehicleAllocationService.GetVehicleAllocationById(request.vehicleAllocationId);
            return OMSResponse.CustomExistsResponse(result);
    }
}