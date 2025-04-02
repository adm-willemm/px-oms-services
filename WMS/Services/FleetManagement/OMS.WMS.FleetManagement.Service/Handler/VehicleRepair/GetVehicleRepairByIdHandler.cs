using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using Mapster;
using MediatR;
using OMS.WMS.FleetManagement.Service.Core.Interfaces;
using OMS.WMS.FleetManagement.Service.Query.VehicleRepair;

namespace OMS.WMS.FleetManagement.Service.Handlers.VehicleRepair;

public class GetVehicleRepairByIdHandler : IRequestHandler<GetVehicleRepairByIdQuery, OMSResponse>
{
    private readonly IVehicleRepairService _vehicleRepairService;
    public GetVehicleRepairByIdHandler(IVehicleRepairService vehicleRepairService)
    {
        _vehicleRepairService = vehicleRepairService;  
    }

    public async Task<OMSResponse> Handle(GetVehicleRepairByIdQuery request, CancellationToken cancellationToken)
    {
        var result = await _vehicleRepairService.GetVehicleRepairById(request.vehicleRepairId);
            return OMSResponse.CustomExistsResponse(result);
    }
}