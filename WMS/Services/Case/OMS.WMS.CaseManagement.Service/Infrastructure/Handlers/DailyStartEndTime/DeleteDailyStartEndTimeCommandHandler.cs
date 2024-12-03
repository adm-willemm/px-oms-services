using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Entities;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using OMS.WMS.CaseManagement.Service.Infrastructure.Commands.DailyStartEndTime;

namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.DailyStartEndTime;

public class DeleteDailyStartEndTimeCommandHandler : IRequestHandler<DeleteDailyStartEndTimeCommand, OMSResponse>
{
    private readonly IDailyStartEndTimeService _dailyStartEndTimeService;
    public DeleteDailyStartEndTimeCommandHandler(IDailyStartEndTimeService dailyStartEndTimeService)
    {
        _dailyStartEndTimeService = dailyStartEndTimeService;
    }

    public async Task<OMSResponse> Handle(DeleteDailyStartEndTimeCommand command, CancellationToken cancellationToken)
    {
        var existingDailyStartEndTime = await _dailyStartEndTimeService.GetDailyStartEndTimeByIdAsync(command.Id);

        if (existingDailyStartEndTime == null)
            return OMSResponse.CustomResponse(false, null, "The data to be deleted for this FA, cannot be found.");


        var result = await _dailyStartEndTimeService.DeleteDailyStartEndTimeAsync(command.Id);
        return OMSResponse.SuccessResponse(result);
    }
}

