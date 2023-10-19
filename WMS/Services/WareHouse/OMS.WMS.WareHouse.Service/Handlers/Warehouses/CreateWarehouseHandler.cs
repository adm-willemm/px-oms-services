using BuildingBlocks.Infrastructure.ExtensionsManager;
using FluentValidation.Results;
using OMS.WMS.Warehouse.Data.Models;
using OMS.WMS.Warehouse.Data.Models.Requests.Warehouses;
using OMS.WMS.Warehouse.Data.Validators.Warehouses;
using OMS.WMS.WareHouse.Service.Commands.WarehouseLocations;
using OMS.WMS.WareHouse.Service.Commands.Warehouses;
using OMS.WMS.WareHouse.Service.Core.Interfaces;

namespace OMS.WMS.WareHouse.Service.Handlers.Warehouses;

public class CreateWarehouseHandler : IRequestHandler<CreateWarehouseCommand, OMSResponse>
{
    private readonly IWarehouseService _warehouseService;
    private readonly IRegionService _regionService;
    private readonly ICompanyService _companyService;
    private readonly IMediator _mediator;
    public CreateWarehouseHandler(IWarehouseService warehouseService, IRegionService regionService,
                                    IMediator mediator, ICompanyService companyService)
    {
        _warehouseService = warehouseService;
        _regionService = regionService;
        _mediator = mediator;
        _companyService = companyService;
    }

    public async Task<OMSResponse> Handle(CreateWarehouseCommand request, CancellationToken cancellationToken)
    {
        var wareHouseRequest = request.CreateWarehouseRequest;

        var validationResult = ValidateRequest(wareHouseRequest);
        if (!validationResult.IsValid)
            return OMSResponse.BadRequestResponse(validationResult.Errors);

        var companyExists = await _companyService.GetCompanyById(request.CompanyId);
        if (companyExists.IsNull())
            return OMSResponse.CustomExistsResponse(companyExists, CustomResponseMessages.NotFound("Company"));

        var regionExists = await _regionService.GetRegionById(wareHouseRequest.RegionId);
        if (regionExists.IsNull())
            return OMSResponse.CustomExistsResponse(companyExists, CustomResponseMessages.NotFound("Region"));

        var result = await _warehouseService.GetWarehouseByGps(wareHouseRequest.GPSLocation, request.CompanyId);
        if (result.IsNotNull())
            return OMSResponse.CustomExistsResponse(result, CustomResponseMessages.AlreadyExists("Warehouse"));

        var createWareHouseResponse = await _warehouseService.CreateWarehouse(wareHouseRequest.ToWarehouseDb(request.CompanyId));
        if (createWareHouseResponse.IsNull())
            return OMSResponse.CustomResponse(false);

        _mediator.Send(new CreateWareHouseLocationCommand(wareHouseRequest.WarehouseLocationRequest, createWareHouseResponse.Id));
        return OMSResponse.CreatedResponse(createWareHouseResponse.ToWarehouseResponse());
    }

    private static ValidationResult ValidateRequest(CreateWarehouseRequest createWarehouseRequest)
     => new CreateWarehouseRequestValidator().Validate(createWarehouseRequest);
}