
namespace OMS.WMS.CaseManagement.Api.Request;

public class GetJobCardsRequest
{
    public BuildingBlocks.Domain.Models.PaginationModel Pagination { get; set; } = new BuildingBlocks.Domain.Models.PaginationModel();
    public Service.Filters.GetJobCardsFilter Filter { get; set; } = new Service.Filters.GetJobCardsFilter();
}
