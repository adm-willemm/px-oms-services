namespace OMS.WMS.Utilities.Service.Infrastructure.Queries;

public record GetStockAuditTypeByIdQuery(int Id) : IRequest<OMSResponse>;
