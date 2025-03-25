namespace OMS.WMS.CaseManagement.Service.Infrastructure.Queries.JobCardActivity;

public record GetJobCardActivityByJobCardTypeIdQuery(int Id) : IRequest<OMSResponse> { }
