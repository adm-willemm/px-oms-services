namespace OMS.WMS.Utilities.Service.Infrastructure.Queries;

public record GetStockAuditTypeByDescriptionQuery(string Description) : IRequest<OMSResponse>;
