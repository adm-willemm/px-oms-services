using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;
using OMS.WMS.WareHouse.Service.Core.Interfaces;
using OMS.WMS.WareHouse.Service.Query.VehicleTypes;

namespace OMS.WMS.WareHouse.Service.Handlers.VehicleTypes;

public class GetVehicleTypeByIdHandler : IRequestHandler<GetVehicleTypeByIdQuery, OMSResponse>
{
    private readonly IVehicleTypeService _vehicleTypeService;
    public GetVehicleTypeByIdHandler(IVehicleTypeService vehicleTypeService)
    {
        _vehicleTypeService = vehicleTypeService;  
    }

    public async Task<OMSResponse> Handle(GetVehicleTypeByIdQuery request, CancellationToken cancellationToken)
    {
        var vehicleType = await _vehicleTypeService.GetVehicleTypeById(request.VehicleTypeId);
        if (vehicleType.IsNull())
            return OMSResponse.CustomExistsResponse(vehicleType);
        return OMSResponse.SuccessResponse(vehicleType.Adapt<VehicleTypeDto>());
    }
}