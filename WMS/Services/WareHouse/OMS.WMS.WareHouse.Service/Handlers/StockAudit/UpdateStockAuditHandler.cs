using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;
using OMS.WMS.Warehouse.Data.Validators.Warehouses;
using OMS.WMS.WareHouse.Service.Commands.Warehouses;
using OMS.WMS.WareHouse.Service.Core.Interfaces;

namespace OMS.WMS.WareHouse.Service.Handlers.StockAudits;
using BuildingBlocks.Domain.Entities;
using OMS.WMS.WareHouse.Service.Commands.StockAudits;

public class UpdateStockAuditHandler : IRequestHandler<UpdateStockAuditCommand, OMSResponse>
{
    private readonly IStockAuditService _stockAuditService;
    public UpdateStockAuditHandler(IStockAuditService stockAuditService)
    {
        _stockAuditService = stockAuditService;
    }

    public async Task<OMSResponse> Handle(UpdateStockAuditCommand request, CancellationToken cancellationToken)
    {

        var existingStockAudit = await _stockAuditService.GetStockAuditById(request.StockAuditDto.Id);
        if (existingStockAudit == null)
            return OMSResponse.CustomExistsResponse(request.StockAuditDto, "Could not find existing Stock Audit record to update!");

        request.StockAuditDto.Created = existingStockAudit.Created;
        request.StockAuditDto.CreatedBy = existingStockAudit.CreatedBy;


        if (!await _stockAuditService.UpdateStockAudit(request.StockAuditDto.Adapt<StockAudit>()))
            return OMSResponse.CustomResponse(false);

        return OMSResponse.SuccessResponse(request.StockAuditDto);
    }
}