namespace OMS.WMS.CaseManagement.Service.Infrastructure.Queries.CrmJobCard;

public record GetJobCardAuditByIdQuery(Guid Id) : IRequest<OMSResponse> { }
