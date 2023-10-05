using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using FluentValidation.Results;
using Mapster;
using OMS.WMS.Warehouse.Data.Models.Requests.WarehouseLocations;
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
        var wareHouse = await _warehouseService.GetWarehouseById(request.WarehouseId);
        if (wareHouse.IsNull())
            return OMSResponse.ErrorResponse("Warehouse does not Exist");

        var wareHouseRequest = request.CreateWarehouseLocationRequest;
        var validationResult = ValidateRequest(wareHouseRequest);
        if (!validationResult.IsValid)
            return OMSResponse.BadRequestResponse(validationResult.Errors);

        var wareHouseLocation = await _locationService.GetWarehouseLocationByBinNumber(wareHouseRequest.BinNumber);
        if (wareHouseLocation.IsNotNull())
            return OMSResponse.CustomExistsResponse(wareHouseLocation);

        wareHouseLocation = await _locationService.GetWarehouseLocationByStore(wareHouseRequest.Store);
        if (wareHouseLocation.IsNotNull())
            return OMSResponse.CustomExistsResponse(wareHouseLocation);

        var createWareHouseResponse = await _locationService.CreateWareHouseLocation(wareHouseRequest.ToWarehouseLocationDb(request.WarehouseId));
        if (createWareHouseResponse.IsNull())
            return OMSResponse.CustomResponse(false, data: "We Could Not Create The Warehouse Location at This time. Please try again later.");
        return OMSResponse.SuccessResponse(createWareHouseResponse.Adapt<WarehouseLocationDto>());
    }

    private static ValidationResult ValidateRequest(CreateWarehouseLocationRequest createWarehouseRequest)
     => new CreateWarehouseLocationRequestValidator().Validate(createWarehouseRequest);
}