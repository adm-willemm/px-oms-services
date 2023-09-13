using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;
using OMS.WMS.WareHouse.Service.Commands.WarehouseLocations;
using OMS.WMS.WareHouse.Service.Core.Interfaces;

namespace OMS.WMS.WareHouse.Service.Handlers.WarehouseLocations;

public class UpdateWarehouseLocationStatusHandler : IRequestHandler<UpdateWarehouseLocationStatusCommand, OMSResponse>
{
    private readonly IWarehouseLocationService _warehouseLocationService;
    public UpdateWarehouseLocationStatusHandler(IWarehouseLocationService warehouseLocationService)
    {
        _warehouseLocationService = warehouseLocationService;
    }

    public async Task<OMSResponse> Handle(UpdateWarehouseLocationStatusCommand request, CancellationToken cancellationToken)
    {
        var wareHouseLocation = await _warehouseLocationService.GetWareHouseLocation(request.WarehouseLocationId, request.WareHouseId);
        if (wareHouseLocation.IsNull())
            return OMSResponse.ErrorResponse("Warehouse Location does not Exist");

        if (request.UpdateWarehouseLocationStatusRequest.IsActive)
        {
            wareHouseLocation.IsDeleted = false;
        }
        wareHouseLocation.IsActive = request.UpdateWarehouseLocationStatusRequest.IsActive;

        if (!await _warehouseLocationService.UpdateWareHouseLocation(wareHouseLocation))
            return OMSResponse.CustomResponse(false);
        return OMSResponse.SuccessResponse(wareHouseLocation.Adapt<WarehouseLocationDto>());
    }
}