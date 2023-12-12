

namespace OMS.WMS.Company.Data.Requests;

public class GetCompanyDocumentsRequest
{
    public BuildingBlocks.Domain.Models.PaginationModel Pagination { get; set; } = new BuildingBlocks.Domain.Models.PaginationModel();
    public Filters.GetCompanyDocumentsFilter Filter { get; set; } = new Filters.GetCompanyDocumentsFilter();
}
