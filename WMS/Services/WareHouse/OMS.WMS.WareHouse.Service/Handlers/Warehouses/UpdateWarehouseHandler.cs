using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;
using OMS.WMS.Warehouse.Data.Validators.Warehouses;
using OMS.WMS.WareHouse.Service.Commands.Warehouses;
using OMS.WMS.WareHouse.Service.Core.Interfaces;

namespace OMS.WMS.WareHouse.Service.Handlers.Warehouses;
using BuildingBlocks.Domain.Entities;

public class UpdateWarehouseHandler : IRequestHandler<UpdateWarehouseCommand, OMSResponse>
{
    private readonly IWarehouseService _warehouseService;
    private readonly IRegionService _regionService;
    public UpdateWarehouseHandler(IWarehouseService warehouseService, IRegionService regionService)
    {
        _warehouseService = warehouseService;
        _regionService = regionService;
    }

    public async Task<OMSResponse> Handle(UpdateWarehouseCommand request, CancellationToken cancellationToken)
    {
        var validationResult = new UpdateWarehouseRequestValidator().Validate(request.WarehouseDto);
        if (!validationResult.IsValid)
            return OMSResponse.BadRequestResponse(validationResult.Errors);

        var existingInventory = await _warehouseService.GetWarehouseById(request.WarehouseDto.Id);
        if (existingInventory == null)
            return OMSResponse.CustomExistsResponse(request.WarehouseDto, "Could not find Warehouse record to update!");

        request.WarehouseDto.Created = existingInventory.Created;
        request.WarehouseDto.CreatedBy = existingInventory.CreatedBy;
        request.WarehouseDto.Modified = DateTimeOffset.Now;

        if (!await _warehouseService.UpdateWarehouse(request.WarehouseDto.Adapt<Warehouse>()))
            return OMSResponse.CustomResponse(false);

        return OMSResponse.SuccessResponse(request.WarehouseDto);
    }
}