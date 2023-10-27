using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;
using OMS.WMS.Warehouse.Data.Validators.WarehouseLocations;
using OMS.WMS.WareHouse.Service.Commands.WarehouseLocations;
using OMS.WMS.WareHouse.Service.Core.Interfaces;

namespace OMS.WMS.WareHouse.Service.Handlers.WarehouseLocations;

public class UpdateWarehouseLocationHandler : IRequestHandler<UpdateWarehouseLocationCommand, OMSResponse>
{
    private readonly IWarehouseLocationService _warehouseLocationService;
    public UpdateWarehouseLocationHandler(IWarehouseLocationService warehouseLocationService)
    {
        _warehouseLocationService = warehouseLocationService;
    }

    public async Task<OMSResponse> Handle(UpdateWarehouseLocationCommand request, CancellationToken cancellationToken)
    {
        var validationResult = new UpdateWarehouseLocationRequestValidator().Validate(request.WarehouseLocationDto);
        if (!validationResult.IsValid)
            return OMSResponse.BadRequestResponse(validationResult.Errors);

        var wareHouse = await _warehouseLocationService.GetWareHouseLocation(request.WarehouseLocationDto.Id, request.WarehouseLocationDto.WarehouseId);
        if (wareHouse.IsNull())
            return OMSResponse.ErrorResponse("Warehouse Location does not Exist");

        if (!await _warehouseLocationService.UpdateWareHouseLocation(request.WarehouseLocationDto.Adapt<WarehouseLocation>()))
            return OMSResponse.CustomResponse(false);

        return OMSResponse.SuccessResponse(request.WarehouseLocationDto);
    }
}