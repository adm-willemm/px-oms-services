using BuildingBlocks.Domain.Models;
using OMS.WMS.CaseManagement.Service.Infrastructure.Queries.DailyStartEndTime;

namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.DailyStartEndTime;

public class GetDailyStartEndTimeByIdCommandHandler : IRequestHandler<GetDailyStartEndTimeByIdQuery, OMSResponse>
{
    private readonly IDailyStartEndTimeService _dailyStartEndTimeService;

    public GetDailyStartEndTimeByIdCommandHandler(IDailyStartEndTimeService dailyStartEndTimeService)
    {
        _dailyStartEndTimeService = dailyStartEndTimeService;
    }

    public async Task<OMSResponse> Handle(GetDailyStartEndTimeByIdQuery query, CancellationToken cancellationToken)
    {
        var data = await _dailyStartEndTimeService.GetDailyStartEndTimeByIdAsync(query.Id);
        var mappedData = data?.Adapt<DailyStartEndTimeDto>();
        return OMSResponse.CustomExistsResponse(mappedData);
    }
}

