using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;
using OMS.WMS.Warehouse.Data.Validators.WarehouseLocations;
using OMS.WMS.WareHouse.Service.Commands.WarehouseLocations;
using OMS.WMS.WareHouse.Service.Core.Interfaces;

namespace OMS.WMS.WareHouse.Service.Handlers.WarehouseLocations;

public class CreateWareHouseLocationHandler : IRequestHandler<CreateWareHouseLocationCommand, OMSResponse>
{
    private readonly IWarehouseService _warehouseService; 
    private readonly IWarehouseLocationService _locationService;
    public CreateWareHouseLocationHandler(IWarehouseLocationService locationService, IWarehouseService warehouseService)
    {
        _warehouseService = warehouseService;
        _locationService = locationService;
    }

    public async Task<OMSResponse> Handle(CreateWareHouseLocationCommand request, CancellationToken cancellationToken)
    {
        var validationResult = new CreateWarehouseLocationRequestValidator().Validate(request.WarehouseLocationDto);
        if (!validationResult.IsValid)
            return OMSResponse.BadRequestResponse(validationResult.Errors);

        var wareHouse = await _warehouseService.GetWarehouseById(request.WarehouseLocationDto.WarehouseId);
        if (wareHouse.IsNull())
            return OMSResponse.CustomExistsResponse(wareHouse, CustomResponseMessages.NotFound("Warehouse"));

        var wareHouseLocation = await _locationService.GetWarehouseLocationByBinNumber(request.WarehouseLocationDto.WarehouseId, request.WarehouseLocationDto.BinNumber);
        if (wareHouseLocation.IsNotNull())
            return OMSResponse.CustomExistsResponse(wareHouseLocation.Adapt<WarehouseLocationDto>(), CustomResponseMessages.AlreadyExists("Warehouse Location"));

        wareHouseLocation = await _locationService.GetWarehouseLocationByStore(request.WarehouseLocationDto.WarehouseId, request.WarehouseLocationDto.Store);
        if (wareHouseLocation.IsNotNull())
            return OMSResponse.CustomExistsResponse(wareHouseLocation.Adapt<WarehouseLocationDto>(), CustomResponseMessages.AlreadyExists("Warehouse Location"));

        var createWareHouseResponse = await _locationService.CreateWareHouseLocation(request.WarehouseLocationDto.Adapt<WarehouseLocation>());
        if (createWareHouseResponse.IsNull())
            return OMSResponse.CustomResponse(false, CustomResponseMessages.NotCreated("Warehouse Location"));
        return OMSResponse.CreatedResponse(createWareHouseResponse.Adapt<WarehouseLocationDto>());
    }
}