namespace OMS.WMS.CaseManagement.Service.Infrastructure.Queries.CrmJobCard;

public record GetJobCardStatusChangesByIdQuery(Guid Id) : IRequest<OMSResponse> { }
