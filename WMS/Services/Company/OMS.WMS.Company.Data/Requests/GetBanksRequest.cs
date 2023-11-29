

namespace OMS.WMS.Company.Data.Requests;

public class GetBanksRequest
{
    public BuildingBlocks.Domain.Models.PaginationModel Pagination { get; set; } = new BuildingBlocks.Domain.Models.PaginationModel();
    public Filters.GetBanksFilter Filter { get; set; } = new Filters.GetBanksFilter();
}
