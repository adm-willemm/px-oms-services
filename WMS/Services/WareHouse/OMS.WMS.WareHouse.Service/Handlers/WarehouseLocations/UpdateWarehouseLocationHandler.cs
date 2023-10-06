using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using FluentValidation.Results;
using Mapster;
using OMS.WMS.Warehouse.Data.Models.Requests.WarehouseLocations;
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
        var wareHouse = await _warehouseLocationService.GetWareHouseLocation(request.WarehouseLocationId,request.WarehouseId);
        if (wareHouse.IsNull())
            return OMSResponse.ErrorResponse("Warehouse Location does not Exist");

        var wareHouseRequest = request.UpdateWarehouseLocationRequest;
        var validationResult = ValidateRequest(wareHouseRequest);
        if (!validationResult.IsValid)
            return OMSResponse.BadRequestResponse(validationResult.Errors);

        wareHouse = UpdateWarehouseLocation(wareHouse, wareHouseRequest);

        if (!await _warehouseLocationService.UpdateWareHouseLocation(wareHouse))
            return OMSResponse.CustomResponse(false);

        return OMSResponse.SuccessResponse(wareHouse.Adapt<WarehouseLocationDto>());
    }

    private static ValidationResult ValidateRequest(UpdateWarehouseLocationRequest updateWarehouseLocationRequest)
     => new UpdateWarehouseLocationRequestValidator().Validate(updateWarehouseLocationRequest);

    private static WarehouseLocation UpdateWarehouseLocation(WarehouseLocation warehouseLocation, UpdateWarehouseLocationRequest updateWarehouseLocationRequest)
    {
        warehouseLocation.Code = updateWarehouseLocationRequest.Code;
        warehouseLocation.Description = updateWarehouseLocationRequest.Description;
        warehouseLocation.Store = updateWarehouseLocationRequest.Store;
        warehouseLocation.BinNumber = updateWarehouseLocationRequest.BinNumber;
        return warehouseLocation;
    }
}
