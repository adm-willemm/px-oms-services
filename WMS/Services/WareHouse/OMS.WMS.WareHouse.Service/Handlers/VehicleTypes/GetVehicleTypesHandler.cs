using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Warehouse.Data.Models.Responses.Warehouses;
using OMS.WMS.WareHouse.Service.Core.Interfaces;
using OMS.WMS.WareHouse.Service.Query.VehicleTypes;

namespace OMS.WMS.WareHouse.Service.Handlers.VehicleTypes;

public class GetVehicleTypesHandler : IRequestHandler<GetVehicleTypesQuery, OMSResponse>
{
    private readonly IVehicleTypeService _vehicleTypeService;
    public GetVehicleTypesHandler(IVehicleTypeService vehicleTypeService)
    {
        _vehicleTypeService = vehicleTypeService;
    }

    public async Task<OMSResponse> Handle(GetVehicleTypesQuery request, CancellationToken cancellationToken)
    {
        var response = await _vehicleTypeService.GetVehicleTypes();
        return OMSResponse.CustomExistsResponse(response.Adapt<List<VehicleTypeResponse>>());
    }
}