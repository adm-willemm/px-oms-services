
using BuildingBlocks.Domain.Filters;
using OMS.WMS.Warehouse.Domain.Models.Requests;
using System.Collections.Generic;
using Entities = BuildingBlocks.Domain.Entities;
using Models = BuildingBlocks.Domain.Models;

namespace OMS.WMS.WareHouse.Service.Core.Interfaces;

public interface IStockAuditService
{
    Task<PageData<Entities.StockAudit>> GetAllStockAudits(Models.PaginationModel paginationModel, GetStockAuditsFilter stockAuditFilter);
    Task<IEnumerable<Entities.StockAuditItem>> GetStockAuditItemsByStockAuditId(Guid stockAuditId);
    Task<bool> UpdateStockAudit(Entities.StockAudit stockAudit);
    Task<Entities.StockAudit> GetStockAuditById(Guid id);
    Task<Entities.StockAudit> CreateStockAudit(Entities.StockAudit stockAudit);

    Task<Entities.StockAuditItem> CreateStockAuditItem(Entities.StockAuditItem stockAuditItem);

    Task<bool> UpdateStockAuditItem(Entities.StockAuditItem stockAuditItem);

    Task<Entities.StockAuditItem> GetStockAuditItemById(Guid id);

    Task<bool> StockAuditItemAlreadyExists(Entities.StockAuditItem stockAuditItem);

    Task<BuildingBlocks.Domain.Models.Response.ProcessWorkflowResponse> CompleteStockAudit(CompleteStockAuditRequest request);

    Task<bool> DeleteStockAuditItem(Guid id);

    Task<bool> OnUpdateStockAuditItemAlreadyExists(Entities.StockAuditItem stockAuditItem);

}