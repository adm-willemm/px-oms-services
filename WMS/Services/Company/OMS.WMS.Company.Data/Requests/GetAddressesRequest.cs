

namespace OMS.WMS.Company.Data.Requests;

public class GetAddressesRequest
{
    public BuildingBlocks.Domain.Models.PaginationModel Pagination { get; set; } = new BuildingBlocks.Domain.Models.PaginationModel();
    public Filters.GetAddressesFilter Filter { get; set; } = new Filters.GetAddressesFilter();
}
