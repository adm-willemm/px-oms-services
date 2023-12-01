using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;
using OMS.WMS.Warehouse.Data.Validators.MobileWarehouses;
using OMS.WMS.WareHouse.Service.Commands.Warehouses;
using OMS.WMS.WareHouse.Service.Core.Interfaces;

namespace OMS.WMS.WareHouse.Service.Handlers.MobileWarehouses;

public class CreateMobileWarehouseHandler : IRequestHandler<CreateMobileWarehouseCommand, OMSResponse>
{
    private readonly IMobileWarehouseService _mobileWarehouseService;
    private readonly IWarehouseService _warehouseService;
    private readonly IVehicleTypeService _vehicleTypeService;
    private readonly IPersonService _personService;
    public CreateMobileWarehouseHandler(IMobileWarehouseService mobileWarehouseService, IVehicleTypeService vehicleTypeService, IPersonService personService, IWarehouseService warehouseService)
    {
        _mobileWarehouseService = mobileWarehouseService;
        _vehicleTypeService = vehicleTypeService;
        _personService = personService;
        _warehouseService = warehouseService;
    }

    public async Task<OMSResponse> Handle(CreateMobileWarehouseCommand request, CancellationToken cancellationToken)
    {
        var validationResult = new CreateMobileWarehouseRequestValidator().Validate(request.MobileWarehouseDto);
        if (!validationResult.IsValid)
            return OMSResponse.BadRequestResponse(validationResult.Errors);

        var warehouseExists = await _warehouseService.GetWarehouseById(request.MobileWarehouseDto.WarehouseId);
        if (warehouseExists.IsNull())
            return OMSResponse.CustomExistsResponse(warehouseExists, CustomResponseMessages.NotFound("Warehouse"));

        var personExists = await _personService.GetPersonById(request.MobileWarehouseDto.PersonId, warehouseExists.CompanyId);
        if (personExists.IsNull())
            return OMSResponse.CustomExistsResponse(personExists, CustomResponseMessages.NotFound("Person"));

        var wareHouseExist = await _mobileWarehouseService.GetMobileWarehouse(request.MobileWarehouseDto.WarehouseId, request.MobileWarehouseDto.PersonId);
        if (wareHouseExist.IsNotNull())
            return OMSResponse.CustomExistsResponse(wareHouseExist, CustomResponseMessages.AlreadyExists("Mobile Warehouse and Person"));

        var vehicleTypeExist = await _vehicleTypeService.GetVehicleTypeById(request.MobileWarehouseDto.VehicelTypeId);
        if (vehicleTypeExist.IsNull())
            return OMSResponse.CustomExistsResponse(vehicleTypeExist, CustomResponseMessages.NotFound("Vehicle Type"));

        request.MobileWarehouseDto.Id = Guid.NewGuid();

        var createWareHouseResponse = await _mobileWarehouseService.CreateMobileWarehouse(request.MobileWarehouseDto.Adapt<MobileWarehouse>());
        if (createWareHouseResponse.IsNull())
            return OMSResponse.CustomResponse(false, CustomResponseMessages.NotCreated("Mobile Warehouse"));
        return OMSResponse.CreatedResponse(createWareHouseResponse.Adapt<MobileWarehouseDto>());
    }
}