namespace OMS.WMS.Utilities.Service.Infrastructure.Queries;

public record GetStockAuditStatusByDescriptionQuery(string Description) : IRequest<OMSResponse>;
