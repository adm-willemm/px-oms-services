

namespace OMS.WMS.Company.Data.Requests;

public class GetPersonsRequest
{
    public BuildingBlocks.Domain.Models.PaginationModel Pagination { get; set; } = new BuildingBlocks.Domain.Models.PaginationModel();
    public Filters.GetPersonsFilter Filter { get; set; } = new Filters.GetPersonsFilter();
}
