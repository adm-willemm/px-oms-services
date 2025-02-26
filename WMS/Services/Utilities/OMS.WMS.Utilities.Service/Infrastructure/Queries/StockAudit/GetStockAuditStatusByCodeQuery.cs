namespace OMS.WMS.Utilities.Service.Infrastructure.Queries;

public record GetStockAuditStatusByCodeQuery(string Code) : IRequest<OMSResponse>;
