using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.WareHouse.Service.Core.Interfaces;
using OMS.WMS.WareHouse.Service.Query.WarehouseTypes;

namespace OMS.WMS.WareHouse.Service.Handlers.WarehouseTypes;

public class GetWarehouseTypesHandler : IRequestHandler<GetWarehouseTypesQuery, OMSResponse>
{
    private readonly IWarehouseTypeService _warehouseTypeService;
    public GetWarehouseTypesHandler(IWarehouseTypeService warehouseTypeService)
    {
        _warehouseTypeService = warehouseTypeService;
    }

    public async Task<OMSResponse> Handle(GetWarehouseTypesQuery request, CancellationToken cancellationToken)
    {
        var response = await _warehouseTypeService.GetWarehouseTypes();
        if (response?.Count() < 1)
            return OMSResponse.CustomExistsResponse(response);

        return OMSResponse.SuccessResponse(response.Adapt<IEnumerable<WarehouseTypeDto>>());
    }
}