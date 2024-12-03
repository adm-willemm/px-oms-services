namespace OMS.WMS.CaseManagement.Service.Infrastructure.Commands.DailyStartEndTime;

public record DeleteDailyStartEndTimeCommand(Guid Id) : IRequest<OMSResponse>;