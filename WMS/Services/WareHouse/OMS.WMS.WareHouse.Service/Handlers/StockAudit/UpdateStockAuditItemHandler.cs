using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;
using OMS.WMS.Warehouse.Data.Validators.Warehouses;
using OMS.WMS.WareHouse.Service.Commands.Warehouses;
using OMS.WMS.WareHouse.Service.Core.Interfaces;

namespace OMS.WMS.WareHouse.Service.Handlers.StockAudits;
using BuildingBlocks.Domain.Entities;
using OMS.WMS.WareHouse.Service.Commands.StockAudits;

public class UpdateStockAuditItemHandler : IRequestHandler<UpdateStockAuditItemCommand, OMSResponse>
{
    private readonly IStockAuditService _stockAuditService;
    public UpdateStockAuditItemHandler(IStockAuditService stockAuditService)
    {
        _stockAuditService = stockAuditService;
    }

    public async Task<OMSResponse> Handle(UpdateStockAuditItemCommand request, CancellationToken cancellationToken)
    {

        var existingStockAudit = await _stockAuditService.GetStockAuditItemById(request.StockAuditItemDto.Id);
        if (existingStockAudit == null)
            return OMSResponse.CustomExistsResponse(request.StockAuditItemDto, "Could not find existing Stock Audit Item record to update!");

        request.StockAuditItemDto.Created = existingStockAudit.Created;
        request.StockAuditItemDto.CreatedBy = existingStockAudit.CreatedBy;


        if (!await _stockAuditService.UpdateStockAuditItem(request.StockAuditItemDto.Adapt<StockAuditItem>()))
            return OMSResponse.CustomResponse(false);

        return OMSResponse.SuccessResponse(request.StockAuditItemDto);
    }
}