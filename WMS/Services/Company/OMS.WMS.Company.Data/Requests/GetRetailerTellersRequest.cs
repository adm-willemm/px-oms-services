

namespace OMS.WMS.Company.Data.Requests;

public class GetRetailerTellersRequest
{
    public BuildingBlocks.Domain.Models.PaginationModel Pagination { get; set; } = new BuildingBlocks.Domain.Models.PaginationModel();
    public Filters.GetRetailerTellersFilter Filter { get; set; } = new Filters.GetRetailerTellersFilter();
}
