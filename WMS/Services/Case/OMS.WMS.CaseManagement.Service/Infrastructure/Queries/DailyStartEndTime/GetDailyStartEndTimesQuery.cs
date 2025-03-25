using BuildingBlocks.Domain.Models.Response;
using MediatR;

namespace OMS.WMS.CaseManagement.Service.Infrastructure.Queries.DailyStartEndTime
{
    public record GetDailyStartEndTimesQuery(BuildingBlocks.Domain.Models.PaginationModel pagination, Filters.GetDailyStartEndTimeFilter Filter) : IRequest<OMSResponse> { }
}

