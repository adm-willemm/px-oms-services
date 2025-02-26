namespace OMS.WMS.Utilities.Service.Infrastructure.Queries;

public record GetStockAuditStatusByIdQuery(int Id) : IRequest<OMSResponse>;
