namespace OMS.WMS.CaseManagement.Service.Infrastructure.Queries.CrmJobCard;

public record GetJobCardByIdQuery(Guid Id) : IRequest<OMSResponse> { }
