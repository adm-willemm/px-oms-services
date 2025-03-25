
namespace OMS.WMS.CaseManagement.Api.Request;

public class GetDailyStartEndTimesRequest
{
    public BuildingBlocks.Domain.Models.PaginationModel Pagination { get; set; } = new BuildingBlocks.Domain.Models.PaginationModel();
    public Service.Filters.GetDailyStartEndTimeFilter Filter { get; set; } = new Service.Filters.GetDailyStartEndTimeFilter();
}
