using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;
using OMS.WMS.Warehouse.Data.Validators.Warehouses;
using OMS.WMS.WareHouse.Service.Commands.Warehouses;
using OMS.WMS.WareHouse.Service.Core.Interfaces;

namespace OMS.WMS.WareHouse.Service.Handlers.StockAudits;
using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using OMS.WMS.WareHouse.Service.Commands.StockAudits;

public class CompleteStockAuditHandler : IRequestHandler<CompleteStockAuditCommand, OMSResponse>
{
    private readonly IStockAuditService _stockAuditService;
    private readonly IRegionService _regionService;
    private readonly ICompanyService _companyService;
    public CompleteStockAuditHandler(IStockAuditService stockAuditService)
    {
        _stockAuditService = stockAuditService;
    }

    public async Task<OMSResponse> Handle(CompleteStockAuditCommand command, CancellationToken cancellationToken)
    {
        var result = await _stockAuditService.CompleteStockAudit(command.request);
        if (result != null)
            return BuildingBlocks.Domain.Models.Response.OMSResponse.CustomResponse(true, result);

        return BuildingBlocks.Domain.Models.Response.OMSResponse.CustomResponse(false);
    }
}