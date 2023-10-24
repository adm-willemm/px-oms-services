using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using FluentValidation.Results;
using Mapster;
using Microsoft.EntityFrameworkCore;
using OMS.WMS.Data;
using OMS.WMS.Warehouse.Data.Models.Requests.MobileWarehouse;
using OMS.WMS.Warehouse.Data.Models.Requests.Warehouses;
using OMS.WMS.Warehouse.Data.Validators.Warehouses;
using OMS.WMS.WareHouse.Service.Commands.Warehouses;
using OMS.WMS.WareHouse.Service.Core.Interfaces;

namespace OMS.WMS.WareHouse.Service.Handlers.Warehouses;

public class CreateMobileWarehouseHandler : IRequestHandler<CreateMobileWarehouseCommand, OMSResponse>
{
    private readonly IWarehouseService _warehouseService;
    private readonly IVehicleTypeService _vehicleTypeService;
    private readonly OMSWMSDbContext _dbContext;
    public CreateMobileWarehouseHandler(IWarehouseService warehouseService, OMSWMSDbContext dbContext, 
                                        IVehicleTypeService vehicleTypeService)
    {
        _warehouseService = warehouseService;
        _dbContext = dbContext;
        _vehicleTypeService = vehicleTypeService;
    }

    public async Task<OMSResponse> Handle(CreateMobileWarehouseCommand request, CancellationToken cancellationToken)
    {
        var wareHouseRequest = request.CreateMobileWarehouseRequest;

        var validationResult = ValidateRequest(wareHouseRequest);
        if (!validationResult.IsValid)
            return OMSResponse.BadRequestResponse(validationResult.Errors);

        var personExists = await _dbContext.People.FirstOrDefaultAsync(x => x.Id == wareHouseRequest.PersonId && x.CompanyId == request.CreateMobileWarehouseRequest.CompanyId,cancellationToken: cancellationToken);
        if (personExists.IsNull())
            return OMSResponse.CustomExistsResponse(personExists, "Person Does Not Exist In Company");

        var wareHouseExist = await _warehouseService.GetWarehouse(request.CreateMobileWarehouseRequest.WarehouseId, request.CreateMobileWarehouseRequest.CompanyId);
        if (wareHouseExist.IsNull())
            return OMSResponse.CustomExistsResponse(wareHouseExist, "Warehouse Is Not Assigned To Company");

        var vehicleTypeExist = await _vehicleTypeService.GetVehicleTypeById(wareHouseRequest.VehicleTypeId);
        if (vehicleTypeExist.IsNull())
            return OMSResponse.CustomExistsResponse(vehicleTypeExist, "Vehicle Type Does Not Exist");

        var createWareHouseResponse = await _warehouseService.CreateMobileWarehouse(wareHouseRequest.ToMobileWarehouseDb(request.CreateMobileWarehouseRequest.WarehouseId));
        return OMSResponse.CreateResponse(createWareHouseResponse.IsNotNull().GetSpCreateResponse<MobileWarehouse>());
    }

    private static ValidationResult ValidateRequest(CreateMobileWarehouseRequest createMobileWarehouseRequest)
    => new CreateMobileWarehouseRequestValidator().Validate(createMobileWarehouseRequest);
}