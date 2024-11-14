namespace OMS.WMS.CaseManagement.Service.Infrastructure.Commands.JobCardActivityResponse;

public record AddJobCardActivityResponseCommand(JobCardActivityResponseInputModel model) : IRequest<OMSResponse>;