namespace OMS.WMS.WareHouse.Service.Query.StockAudits;

public record GetStockAuditByIdQuery(Guid StockAuditId) : IRequest<OMSResponse>;