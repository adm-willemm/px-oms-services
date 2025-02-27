using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;
using OMS.WMS.Warehouse.Data.Validators.Warehouses;
using OMS.WMS.WareHouse.Service.Commands.Warehouses;
using OMS.WMS.WareHouse.Service.Core.Interfaces;

namespace OMS.WMS.WareHouse.Service.Handlers.StockAudits;
using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using OMS.WMS.WareHouse.Service.Commands.StockAudits;

public class CreateStockAuditItemHandler : IRequestHandler<CreateStockAuditItemCommand, OMSResponse>
{
    private readonly IStockAuditService _stockAuditService;
    public CreateStockAuditItemHandler(IStockAuditService stockAuditService)
    {
        _stockAuditService = stockAuditService;
    }

    public async Task<OMSResponse> Handle(CreateStockAuditItemCommand request, CancellationToken cancellationToken)
    {
        var createStockAuditResponse = await _stockAuditService.CreateStockAuditItem(request.stockAuditItemDto.Adapt<StockAuditItem>());
        if (createStockAuditResponse.IsNull())
            return OMSResponse.CustomResponse(false);
        return OMSResponse.CreatedResponse(createStockAuditResponse);
    }
}