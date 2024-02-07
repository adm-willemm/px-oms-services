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

        if (request.WarehouseDto.CompanyId != null && request.WarehouseDto.CompanyId.HasValue)
        {
            var result = await _warehouseService.GetWarehouse(request.WarehouseDto.Id, request.WarehouseDto.CompanyId.Value);
            if (result.IsNull())
                return OMSResponse.ErrorResponse(CustomResponseMessages.NotFound("Warehouse"));
        } else
        {
            var result = await _warehouseService.GetWarehouseById(request.WarehouseDto.Id);
            if (result.IsNull())
                return OMSResponse.ErrorResponse(CustomResponseMessages.NotFound("Warehouse"));
        }

        var regionExists = await _regionService.GetRegionById(request.WarehouseDto.RegionId);
        if (regionExists.IsNull())
            return OMSResponse.ErrorResponse(CustomResponseMessages.NotFound("Region"));

        if (!await _warehouseService.UpdateWarehouse(request.WarehouseDto.Adapt<Warehouse>()))
            return OMSResponse.CustomResponse(false);

        return OMSResponse.SuccessResponse(request.WarehouseDto);
    }
}