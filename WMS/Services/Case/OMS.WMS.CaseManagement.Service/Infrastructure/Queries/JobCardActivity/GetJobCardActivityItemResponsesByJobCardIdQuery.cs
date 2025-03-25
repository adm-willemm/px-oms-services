namespace OMS.WMS.CaseManagement.Service.Infrastructure.Queries.JobCardActivityItemResponse;

public record GetJobCardActivityItemResponsesByJobCardIdQuery(Guid Id) : IRequest<OMSResponse> { }
