
namespace OMS.WMS.CaseManagement.Api.Request;

public class GetCRMCasesRequest
{
    public BuildingBlocks.Domain.Models.PaginationModel Pagination { get; set; } = new BuildingBlocks.Domain.Models.PaginationModel();
    public Service.Filters.GetCRMCasesFilter Filter { get; set; } = new Service.Filters.GetCRMCasesFilter();
}
