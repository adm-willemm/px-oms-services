namespace OMS.WMS.CaseManagement.Service.Infrastructure.Queries.CrmJobCard;

public record GetJobCardOperatingTimeByIdQuery(Guid Id) : IRequest<OMSResponse> { }
