namespace OMS.WMS.CaseManagement.Service.Infrastructure.Queries.DailyStartEndTime;

public record GetDailyStartEndTimeByIdQuery(Guid Id) : IRequest<OMSResponse> { }
