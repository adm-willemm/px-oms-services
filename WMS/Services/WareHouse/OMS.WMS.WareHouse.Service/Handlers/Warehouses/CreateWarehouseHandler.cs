using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;
using OMS.WMS.Warehouse.Data.Validators.Warehouses;
using OMS.WMS.WareHouse.Service.Commands.Warehouses;
using OMS.WMS.WareHouse.Service.Core.Interfaces;

namespace OMS.WMS.WareHouse.Service.Handlers.Warehouses;
using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;

public class CreateWarehouseHandler : IRequestHandler<CreateWarehouseCommand, OMSResponse>
{
    private readonly IWarehouseService _warehouseService;
    private readonly IRegionService _regionService;
    private readonly ICompanyService _companyService;
    public CreateWarehouseHandler(IWarehouseService warehouseService, IRegionService regionService, ICompanyService companyService)
    {
        _warehouseService = warehouseService;
        _regionService = regionService;
        _companyService = companyService;
    }

    public async Task<OMSResponse> Handle(CreateWarehouseCommand request, CancellationToken cancellationToken)
    {
        var validationResult = new CreateWarehouseRequestValidator().Validate(request.WarehouseDto);
        if (!validationResult.IsValid)
            return OMSResponse.BadRequestResponse(validationResult.Errors);

        if (request.WarehouseDto.CompanyId != null && request.WarehouseDto.CompanyId.HasValue)
        {
            var companyExists = await _companyService.GetCompanyById(request.WarehouseDto.CompanyId.Value);
            if (companyExists.IsNull())
                return OMSResponse.CustomExistsResponse(companyExists, CustomResponseMessages.NotFound("Company"));
        }

        var regionExists = await _regionService.GetRegionById(request.WarehouseDto.RegionId);
        if (regionExists.IsNull())
            return OMSResponse.CustomExistsResponse(regionExists, CustomResponseMessages.NotFound("Region"));

        if (request.WarehouseDto.CompanyId != null && request.WarehouseDto.CompanyId.HasValue)
        {
            var result = await _warehouseService.GetWarehouseByGps(request.WarehouseDto.GPSLocation, request.WarehouseDto.CompanyId.Value);
            if (result.IsNotNull())
            {
                Warehouse nullWarehouse = null;
                return OMSResponse.CustomExistsResponse(nullWarehouse, CustomResponseMessages.AlreadyExists("Warehouse"));
            }
        }
        else
        {
            var result = await _warehouseService.GetWarehouseByGps(request.WarehouseDto.GPSLocation);
            if (result.IsNotNull())
            {
                Warehouse nullWarehouse = null;
                return OMSResponse.CustomExistsResponse(nullWarehouse, CustomResponseMessages.AlreadyExists("Warehouse"));
            }
        }
            
        request.WarehouseDto.Id = Guid.NewGuid();
        request.WarehouseDto.IsActive = true;
        var createWareHouseResponse = await _warehouseService.CreateWarehouse(request.WarehouseDto.Adapt<Warehouse>());
        if (createWareHouseResponse.IsNull())
            return OMSResponse.CustomResponse(false);
        return OMSResponse.CreatedResponse(createWareHouseResponse.Adapt<WarehouseDto>());
    }
}