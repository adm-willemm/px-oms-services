namespace OMS.WMS.Utilities.Service.Infrastructure.Queries;

public record GetStockAuditTypeByCodeQuery(string Code) : IRequest<OMSResponse>;
