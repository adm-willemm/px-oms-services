using BuildingBlocks.Domain.Models;

namespace OMS.WMS.WareHouse.Service.Query.Warehouses;

public record GetStockAuditItemsByStockAuditIdQuery(Guid StockAuditId) : IRequest<OMSResponse>;