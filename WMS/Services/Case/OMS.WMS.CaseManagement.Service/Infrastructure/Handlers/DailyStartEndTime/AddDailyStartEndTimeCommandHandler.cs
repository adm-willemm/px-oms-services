using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Entities;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using OMS.WMS.CaseManagement.Service.Infrastructure.Commands.DailyStartEndTime;

namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.DailyStartEndTime;

public class AddDailyStartEndTimeCommandHandler : IRequestHandler<AddDailyStartEndTimeCommand, OMSResponse>
{
    private readonly IDailyStartEndTimeService _dailyStartEndTimeService;
    public AddDailyStartEndTimeCommandHandler(IDailyStartEndTimeService dailyStartEndTimeService)
    {
        _dailyStartEndTimeService = dailyStartEndTimeService;
    }

    public async Task<OMSResponse> Handle(AddDailyStartEndTimeCommand command, CancellationToken cancellationToken)
    {
        var existingDailyStartEndTime = await _dailyStartEndTimeService.VerifyDailyStartEndTimeExistsAsync(command.model.Adapt<BuildingBlocks.Domain.Entities.DailyStartEndTime>());

        if (existingDailyStartEndTime)
            return OMSResponse.RecordExistsConflictResponse(existingDailyStartEndTime, "The data for this FA and date already exist.");

        command.model.Id = Guid.NewGuid();
        command.model.Created = DateTimeOffset.Now;
        command.model.Modified = DateTimeOffset.Now;
        var team = await _dailyStartEndTimeService.CreateDailyStartEndTimeAsync(command.model.Adapt<BuildingBlocks.Domain.Entities.DailyStartEndTime>());
        return OMSResponse.SuccessResponse(team);
    }
}

