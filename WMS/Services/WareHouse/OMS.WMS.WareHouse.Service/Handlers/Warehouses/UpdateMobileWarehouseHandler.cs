using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;
using OMS.WMS.Warehouse.Data.Validators.MobileWarehouses;
using OMS.WMS.WareHouse.Service.Commands.Warehouses;
using OMS.WMS.WareHouse.Service.Core.Interfaces;

namespace OMS.WMS.WareHouse.Service.Handlers.Warehouses;

public class UpdateMobileWarehouseHandler : IRequestHandler<UpdateMobileWarehouseCommand, OMSResponse>
{
    private readonly IMobileWarehouseService _mobileWarehouseService;  
    private readonly IWarehouseService _warehouseService; 
    private readonly IVehicleTypeService _vehicleTypeService;
    private readonly IPersonService _personService;
    public UpdateMobileWarehouseHandler(IWarehouseService warehouseService, IVehicleTypeService vehicleTypeService,
                                        IMobileWarehouseService mobileWarehouseService, IPersonService personService)
    {
        _warehouseService = warehouseService;
        _vehicleTypeService = vehicleTypeService;
        _personService = personService;
        _mobileWarehouseService = mobileWarehouseService;
    }

    public async Task<OMSResponse> Handle(UpdateMobileWarehouseCommand request, CancellationToken cancellationToken)
    {
        var validationResult = new UpdateMobileWarehouseRequestValidator().Validate(request.MobileWarehouseDto);
        if (!validationResult.IsValid)
            return OMSResponse.BadRequestResponse(validationResult.Errors);

        var warehouseExists = await _warehouseService.GetWarehouseById(request.MobileWarehouseDto.WarehouseId);
        if (warehouseExists.IsNull())
            return OMSResponse.CustomExistsResponse(warehouseExists, CustomResponseMessages.NotFound("Warehouse"));

        var personExists = await _personService.GetPersonById(request.MobileWarehouseDto.PersonId, warehouseExists.CompanyId);
        if (personExists.IsNull())
            return OMSResponse.CustomExistsResponse(personExists, CustomResponseMessages.NotFound("Person"));          

        var vehicleTypeExist = await _vehicleTypeService.GetVehicleTypeById(request.MobileWarehouseDto.VehicelTypeId);
        if (vehicleTypeExist.IsNull())
            return OMSResponse.CustomExistsResponse(vehicleTypeExist, CustomResponseMessages.NotFound("Vehicle Type"));

        var wareHouseExist = await _mobileWarehouseService.GetMobileWarehouse(request.MobileWarehouseDto.WarehouseId, request.MobileWarehouseDto.PersonId);
        if (wareHouseExist.IsNotNull())
            return OMSResponse.CustomExistsResponse(wareHouseExist, CustomResponseMessages.AlreadyExists("Mobile Warehouse and Person"));

        if (!await _mobileWarehouseService.UpdateMobileWarehouse(request.MobileWarehouseDto.Adapt<MobileWarehouse>()))
            return OMSResponse.CustomResponse(false, CustomResponseMessages.NotUpdated("Mobile Warehouse"));
        return OMSResponse.SuccessResponse(request.MobileWarehouseDto);
    }
}