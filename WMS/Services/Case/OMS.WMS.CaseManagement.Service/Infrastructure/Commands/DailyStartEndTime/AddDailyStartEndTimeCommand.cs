namespace OMS.WMS.CaseManagement.Service.Infrastructure.Commands.DailyStartEndTime;

public record AddDailyStartEndTimeCommand(BuildingBlocks.Domain.Models.DailyStartEndTimeDto model) : IRequest<OMSResponse>;