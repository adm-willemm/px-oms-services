using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;
using OMS.WMS.WareHouse.Service.Commands.Warehouses;
using OMS.WMS.WareHouse.Service.Core.Interfaces;

namespace OMS.WMS.WareHouse.Service.Handlers.Warehouses;

public class DeleteWarehouseHandler : IRequestHandler<DeleteWarehouseCommand, OMSResponse>
{
    private readonly IWarehouseService _warehouseService;
    public DeleteWarehouseHandler(IWarehouseService warehouseService)
    {
        _warehouseService = warehouseService; 
    }

    public async Task<OMSResponse> Handle(DeleteWarehouseCommand request, CancellationToken cancellationToken)
    {
        var result = await _warehouseService.GetWarehouse(request.WarehouseId, request.CompanyId);
        if (result.IsNull())
            return OMSResponse.CustomExistsResponse(result);

        
        result.IsDeleted = true;
        result.IsActive = false;

        if (!await _warehouseService.UpdateWarehouse(result))
            return OMSResponse.CustomResponse(false);
        return OMSResponse.SuccessResponse(result.Adapt<WarehouseDto>());
    }
}