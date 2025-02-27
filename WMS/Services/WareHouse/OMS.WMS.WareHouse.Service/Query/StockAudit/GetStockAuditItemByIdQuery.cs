namespace OMS.WMS.WareHouse.Service.Query.StockAudits;

public record GetStockAuditItemByIdQuery(Guid StockAuditItemId) : IRequest<OMSResponse>;