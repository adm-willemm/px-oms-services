using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;
using OMS.WMS.Warehouse.Data.Validators.Warehouses;
using OMS.WMS.WareHouse.Service.Commands.Warehouses;
using OMS.WMS.WareHouse.Service.Core.Interfaces;

namespace OMS.WMS.WareHouse.Service.Handlers.StockAudits;
using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using OMS.WMS.WareHouse.Service.Commands.StockAudits;

public class CreateStockAuditHandler : IRequestHandler<CreateStockAuditCommand, OMSResponse>
{
    private readonly IStockAuditService _stockAuditService;
    private readonly IRegionService _regionService;
    private readonly ICompanyService _companyService;
    public CreateStockAuditHandler(IStockAuditService stockAuditService)
    {
        _stockAuditService = stockAuditService;
    }

    public async Task<OMSResponse> Handle(CreateStockAuditCommand request, CancellationToken cancellationToken)
    {
        var createStockAuditResponse = await _stockAuditService.CreateStockAudit(request.stockAuditDto.Adapt<StockAudit>());
        if (createStockAuditResponse.IsNull())
            return OMSResponse.CustomResponse(false);
        return OMSResponse.CreatedResponse(createStockAuditResponse);
    }
}