using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using FluentValidation.Results;
using Mapster;
using Microsoft.EntityFrameworkCore;
using OMS.WMS.Data;
using OMS.WMS.Warehouse.Data.Models.Requests.Warehouses;
using OMS.WMS.Warehouse.Data.Validators.Warehouses;
using OMS.WMS.WareHouse.Service.Commands.Warehouses;
using OMS.WMS.WareHouse.Service.Core.Interfaces;

namespace OMS.WMS.WareHouse.Service.Handlers.Warehouses;

public class UpdateWarehouseHandler : IRequestHandler<UpdateWarehouseCommand, OMSResponse>
{
    private readonly IWarehouseService _warehouseService;
    private readonly OMSWMSDbContext _dbContext;
    public UpdateWarehouseHandler(IWarehouseService warehouseService, OMSWMSDbContext oMSWMSDbContext)
    {
        _warehouseService = warehouseService;
        _dbContext = oMSWMSDbContext;
    }

    public async Task<OMSResponse> Handle(UpdateWarehouseCommand request, CancellationToken cancellationToken)
    {
        var wareHouseRequest = request.UpdateWarehouseRequest;

        var validationResult = ValidateRequest(wareHouseRequest);
        if (!validationResult.IsValid)
            return OMSResponse.BadRequestResponse(validationResult.Errors);

        var result = await _warehouseService.GetWarehouse(request.WarehouseId, request.CompanyId);
        if (result.IsNotNull())
            return OMSResponse.CustomExistsResponse(result);

        var regionExists = await _dbContext.Regions.FirstOrDefaultAsync(x => x.Id == wareHouseRequest.RegionId, cancellationToken: cancellationToken);
        if (regionExists.IsNull())
            return OMSResponse.ErrorResponse("Region does not Exist");

        result = UpdateWarehouse(result, wareHouseRequest);

        if (!await _warehouseService.UpdateWarehouse(result))
            return OMSResponse.CustomResponse(false);

        return OMSResponse.SuccessResponse(result.Adapt<WarehouseDto>());
    }

    private static ValidationResult ValidateRequest(UpdateWarehouseRequest updateWarehouseRequest)
     => new UpdateWarehouseRequestValidator().Validate(updateWarehouseRequest);


    private static BuildingBlocks.Domain.Entities.Warehouse UpdateWarehouse(BuildingBlocks.Domain.Entities.Warehouse warehouse, UpdateWarehouseRequest updateWarehouseRequest)
    {
        warehouse.RegionId = updateWarehouseRequest.RegionId;
        warehouse.WarehouseTypeId = updateWarehouseRequest.WarehouseTypeId;
        warehouse.ParentWarehouseId = updateWarehouseRequest.ParentWarehouseId;
        warehouse.Code = updateWarehouseRequest.Code;
        warehouse.Description = updateWarehouseRequest.Description;
        warehouse.GPSLocation = updateWarehouseRequest.GPSLocation;
        warehouse.Notes = updateWarehouseRequest.Notes;
        warehouse.SageEvoTypeId = updateWarehouseRequest.SageEvoTypeId;
        warehouse.CanReceive = updateWarehouseRequest.CanReceive;
        warehouse.CanReceivePR = updateWarehouseRequest.CanReceivePR;
        warehouse.CanDispatch = updateWarehouseRequest.CanDispatch;
        warehouse.AllowBuyInto = updateWarehouseRequest.AllowBuyInto;
        warehouse.AllowSellFrom = updateWarehouseRequest.AllowSellFrom;
        warehouse.AllowNegativeStock = updateWarehouseRequest.AllowNegativeStock;
        warehouse.AllowBinLocations = updateWarehouseRequest.AllowBinLocations;
        return warehouse;
    }
}
