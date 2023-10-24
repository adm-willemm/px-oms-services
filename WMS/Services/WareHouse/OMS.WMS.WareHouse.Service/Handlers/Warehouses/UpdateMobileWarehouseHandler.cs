using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using FluentValidation.Results;
using Mapster;
using Microsoft.EntityFrameworkCore;
using OMS.WMS.Data;
using OMS.WMS.Warehouse.Data.Models.Requests.MobileWarehouse;
using OMS.WMS.Warehouse.Data.Validators.Warehouses;
using OMS.WMS.WareHouse.Service.Commands.Warehouses;
using OMS.WMS.WareHouse.Service.Core.Interfaces;

namespace OMS.WMS.WareHouse.Service.Handlers.Warehouses;

public class UpdateMobileWarehouseHandler : IRequestHandler<UpdateMobileWarehouseCommand, OMSResponse>
{
    private readonly IWarehouseService _warehouseService; 
    private readonly IVehicleTypeService _vehicleTypeService;
    private readonly OMSWMSDbContext _dbContext;
    public UpdateMobileWarehouseHandler(IWarehouseService warehouseService, OMSWMSDbContext dbContext,
                                        IVehicleTypeService vehicleTypeService)
    {
        _warehouseService = warehouseService;
        _dbContext = dbContext;
        _vehicleTypeService = vehicleTypeService;
    }

    public async Task<OMSResponse> Handle(UpdateMobileWarehouseCommand request, CancellationToken cancellationToken)
    {
        var wareHouseRequest = request.UpdateMobileWarehouseRequest;

        var validationResult = ValidateRequest(wareHouseRequest);
        if (!validationResult.IsValid)
            return OMSResponse.BadRequestResponse(validationResult.Errors);

        var wareHouseExist = await _warehouseService.GetWarehouse(request.UpdateMobileWarehouseRequest.WarehouseId, request.UpdateMobileWarehouseRequest.CompanyId);
        if (wareHouseExist.IsNull())
            return OMSResponse.CustomExistsResponse(wareHouseExist, "Warehouse Is Not Assigned To Company");

        var vehicleTypeExist = await _vehicleTypeService.GetVehicleTypeById(wareHouseRequest.VehicelTypeId);
        if (vehicleTypeExist.IsNull())
            return OMSResponse.CustomExistsResponse(vehicleTypeExist, "Vehicle Type Does Not Exist");

        var mobileWarehouseExists = await _warehouseService.GetMobileWarehouse(request.UpdateMobileWarehouseRequest.WarehouseId, wareHouseRequest.RegistrationNo);
        if (mobileWarehouseExists.IsNull())
            return OMSResponse.CustomExistsResponse(mobileWarehouseExists, "Mobile Warehouse Does Not Exists");

        var personExists = await _dbContext.People.FirstOrDefaultAsync(x => x.Id == wareHouseRequest.PersonId && x.CompanyId == request.UpdateMobileWarehouseRequest.CompanyId, cancellationToken: cancellationToken);
        if (personExists.IsNull())
            return OMSResponse.CustomExistsResponse(personExists, "Person Does Not Exist In Company");           


        mobileWarehouseExists.PersonId = wareHouseRequest.PersonId;
        mobileWarehouseExists.VehicelTypeId = wareHouseRequest.VehicelTypeId;
        mobileWarehouseExists.MakeModel = wareHouseRequest.MakeModel;
        mobileWarehouseExists.RegistrationNo = wareHouseRequest.RegistrationNo;

        var updateWarehouseResponse = await _warehouseService.UpdateMobileWarehouse(mobileWarehouseExists);
        return OMSResponse.UpdateResponse(mobileWarehouseExists.IsNotNull().GetSpUpdateResponse<MobileWarehouse>());
    }

    private static ValidationResult ValidateRequest(UpdateMobileWarehouseRequest updateMobileWarehouseRequest)
    => new UpdateMobileWarehouseRequestValidator().Validate(updateMobileWarehouseRequest);
}