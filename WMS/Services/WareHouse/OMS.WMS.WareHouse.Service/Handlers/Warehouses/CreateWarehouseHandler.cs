using BuildingBlocks.Infrastructure.ExtensionsManager;
using FluentValidation.Results;
using Microsoft.EntityFrameworkCore;
using OMS.WMS.Data;
using OMS.WMS.Warehouse.Data.Models.Requests.Warehouses;
using OMS.WMS.Warehouse.Data.Validators.Warehouses;
using OMS.WMS.WareHouse.Service.Commands.Warehouses;
using OMS.WMS.WareHouse.Service.Core.Interfaces;
using OMS.WMS.Warehouse.Data.Models;
using OMS.WMS.WareHouse.Service.Commands.WarehouseLocations;

namespace OMS.WMS.WareHouse.Service.Handlers.Warehouses;

public class CreateWarehouseHandler : IRequestHandler<CreateWarehouseCommand, OMSResponse>
{
    private readonly IWarehouseService _warehouseService;
    private readonly OMSWMSDbContext _dbContext;
    private readonly IMediator _mediator;
    public CreateWarehouseHandler(IWarehouseService warehouseService, OMSWMSDbContext oMSWMSDbContext,
                                    IMediator mediator)
    {
        _warehouseService = warehouseService;
        _dbContext = oMSWMSDbContext;
        _mediator = mediator;
    }

    public async Task<OMSResponse> Handle(CreateWarehouseCommand request, CancellationToken cancellationToken)
    {
        var wareHouseRequest = request.CreateWarehouseRequest;

        var validationResult = ValidateRequest(wareHouseRequest);
        if (!validationResult.IsValid)
            return OMSResponse.BadRequestResponse(validationResult.Errors);

        var companyExists = await _dbContext.Companies.FirstOrDefaultAsync(x => x.Id == request.CompanyId, cancellationToken: cancellationToken);
        if (companyExists.IsNull())
            return OMSResponse.ErrorResponse("Company does not Exist");

        var regionExists = await _dbContext.Regions.FirstOrDefaultAsync(x => x.Id == wareHouseRequest.RegionId, cancellationToken: cancellationToken);
        if (regionExists.IsNull())
            return OMSResponse.ErrorResponse("Region does not Exist");

        var result = await _warehouseService.GetWarehouseByGps(wareHouseRequest.GPSLocation, request.CompanyId);
        if (result.IsNotNull())
            return OMSResponse.CustomExistsResponse(result);

        var createWareHouseResponse = await _warehouseService.CreateWarehouse(wareHouseRequest.ToWarehouseDb(request.CompanyId));
        if (createWareHouseResponse.IsNull())
            return OMSResponse.CustomResponse(false,data: "We Could Not Create The Warehouse at This time. Please try again later.");

        _mediator.Send(new CreateWareHouseLocationCommand(wareHouseRequest.WarehouseLocationRequest, createWareHouseResponse.Id));
        return OMSResponse.SuccessResponse(createWareHouseResponse.ToWarehouseResponse());
    }

    private static ValidationResult ValidateRequest(CreateWarehouseRequest createWarehouseRequest)
     => new CreateWarehouseRequestValidator().Validate(createWarehouseRequest);
}