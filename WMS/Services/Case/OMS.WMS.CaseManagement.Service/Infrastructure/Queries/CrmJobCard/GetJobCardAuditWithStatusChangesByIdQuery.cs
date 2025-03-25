namespace OMS.WMS.CaseManagement.Service.Infrastructure.Queries.CrmJobCard;

public record GetJobCardAuditWithStatusChangesByIdQuery(Guid Id) : IRequest<OMSResponse> { }
