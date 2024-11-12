namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.DailyStartEndTime;

using BuildingBlocks.Domain.Models;
using OMS.WMS.CaseManagement.Service.Infrastructure.Queries.DailyStartEndTime;

public class GetDailyStartEndTimesCommandHandler : IRequestHandler<GetDailyStartEndTimesQuery, OMSResponse>
{
    private readonly IDailyStartEndTimeService _dailyStartEndTimeService;

    public GetDailyStartEndTimesCommandHandler(IDailyStartEndTimeService dailyStartEndTimeService)
    {
        _dailyStartEndTimeService = dailyStartEndTimeService;
    }

    public async Task<OMSResponse> Handle(Queries.DailyStartEndTime.GetDailyStartEndTimesQuery query, CancellationToken cancellationToken)
    {
        var data = await _dailyStartEndTimeService.GetDailyStartEndTimesAsync(query.pagination, query.Filter, cancellationToken);
        var result = data.EntityData;
        var mappedData = result.Adapt<List<DailyStartEndTimeDto>>();

        return OMSResponse.CustomExistsResponse(
                    new
                    {
                        Data = mappedData,
                        CurrentPage = query.pagination.Page,
                        PageSize = query.pagination.PageSize,
                        OrderBy = query.pagination.SortBy,
                        TotalPages = (int)Math.Ceiling(data.TotalCount / (double)query.pagination.PageSize)
                    });
    }
}

