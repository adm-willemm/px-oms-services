using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;
using OMS.WMS.Warehouse.Data.Validators.Warehouses;
using OMS.WMS.WareHouse.Service.Commands.Warehouses;
using OMS.WMS.WareHouse.Service.Core.Interfaces;

namespace OMS.WMS.WareHouse.Service.Handlers.StockAudits;
using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Enums;
using BuildingBlocks.Domain.Models;
using OMS.WMS.WareHouse.Service.Commands.StockAudits;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

public class DeleteStockAuditItemHandler : IRequestHandler<DeleteStockAuditItemCommand, OMSResponse>
{
    private readonly IStockAuditService _stockAuditService;
    public DeleteStockAuditItemHandler(IStockAuditService stockAuditService)
    {
        _stockAuditService = stockAuditService;
    }

    public async Task<OMSResponse> Handle(DeleteStockAuditItemCommand request, CancellationToken cancellationToken)
    {
        var instance = await _stockAuditService.GetStockAuditItemById(request.Id);

        if (instance.IsNull())
            return OMSResponse.CustomExistsResponse(request, "Could not find a Stock Audit Item record to delete!");


        var stockAudit = await _stockAuditService.GetStockAuditById(instance.StockAuditId);

        if (stockAudit.IsNull())
            return OMSResponse.CustomExistsResponse(request, "Could not find a Stock Audit Linked to Item record to delete!");

        if (stockAudit.StockAuditStatusId == (int)StockAuditStatusEnum.Completed) //Completed
            return OMSResponse.CustomResponse(false, request, "Stock Audit status needs to be New or Saved");

        var result = await _stockAuditService.DeleteStockAuditItem(instance.Id);

        return OMSResponse.CustomResponse(result);
    }
}