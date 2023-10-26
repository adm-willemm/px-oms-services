
namespace OMS.WMS.Company.Data.Requests
{
    public class GetCompaniesRequest
    {
        public BuildingBlocks.Domain.Models.PaginationModel Pagination { get; set; } = new BuildingBlocks.Domain.Models.PaginationModel();
        public Filters.GetCompaniesFilter Filter { get; set; } = new Filters.GetCompaniesFilter();
    }
}
