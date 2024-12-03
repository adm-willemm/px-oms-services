using OMS.WMS.CaseManagement.Service.Infrastructure.Commands.DailyStartEndTime;

namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.DailyStartEndTime;

public class UpdateDailyStartEndTimeCommandHandler : IRequestHandler<UpdateDailyStartEndTimeCommand, OMSResponse>
{
    private readonly IDailyStartEndTimeService _dailyStartEndTimeService;

    public UpdateDailyStartEndTimeCommandHandler(IDailyStartEndTimeService dailyStartEndTimeService)
    {
        _dailyStartEndTimeService = dailyStartEndTimeService;
    }

    public async Task<OMSResponse> Handle(UpdateDailyStartEndTimeCommand command, CancellationToken cancellationToken)
    {
       
        var existingDailyStartEndTime = await _dailyStartEndTimeService.GetDailyStartEndTimeByIdAsync(command.model.Id);

        if (existingDailyStartEndTime.IsNotNull())
        {
            var created = existingDailyStartEndTime.Created;
            var createdBy = existingDailyStartEndTime.CreatedBy;

            var mappedDailyStartEndTime = command.model.Adapt(existingDailyStartEndTime);

            mappedDailyStartEndTime.Created = created;
            mappedDailyStartEndTime.CreatedBy = createdBy;
            mappedDailyStartEndTime.Modified = DateTimeOffset.Now;
            mappedDailyStartEndTime.IsActive = true;
            mappedDailyStartEndTime.IsDeleted = false;

            var result = await _dailyStartEndTimeService.UpdateDailyStartEndTimeAsync(mappedDailyStartEndTime);
            return OMSResponse.CustomResponse(result);
        }
        return OMSResponse.CustomResponse(false);
    }
}

