using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using OMS.WMS.WareHouse.Service.Commands.Warehouses;
using OMS.WMS.WareHouse.Service.Core.Interfaces;
using OMS.WMS.Warehouse.Data.Requests.Warehouses;
using OMS.WMS.Data;
using Microsoft.EntityFrameworkCore;
using Mapster;

namespace OMS.WMS.WareHouse.Service.Handlers.Warehouses;

public class CreateWarehouseHandler : IRequestHandler<CreateWarehouseCommand, OMSResponse>
{
    private readonly IWarehouseService _warehouseService;
    private readonly OMSWMSDbContext _dbContext;
    public CreateWarehouseHandler(IWarehouseService warehouseService, OMSWMSDbContext oMSWMSDbContext)
    {
        _warehouseService = warehouseService;
        _dbContext = oMSWMSDbContext;
    }

    public async Task<OMSResponse> Handle(CreateWarehouseCommand request, CancellationToken cancellationToken)
    {
        var wareHouseRequest = request.CreateWarehouseRequest;

        var companyExists = await _dbContext.Companies.FirstOrDefaultAsync(x => x.Id == request.CompanyId, cancellationToken: cancellationToken);
        if (companyExists.IsNull())
            return OMSResponse.ErrorResponse("Company does not Exist");


        var result = await _warehouseService.GetWarehouseByGps(wareHouseRequest.GPSLocation, request.CompanyId);
        if (result.IsNotNull())
            return OMSResponse.CustomExistsResponse(result);

        var createWareHouseResponse = await _warehouseService.CreateWarehouse(wareHouseRequest.ToWarehouseDb(request.CompanyId));
        if (createWareHouseResponse.IsNull())
            return OMSResponse.CustomResponse(false,data: "We Could Not Create The Warehouse at This time. Please try again later.");
        return OMSResponse.SuccessResponse(createWareHouseResponse.Adapt<WarehouseDto>());
    }
}