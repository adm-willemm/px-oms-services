

namespace OMS.WMS.Address.Data.Requests;

public class GetAddressRequest
{
    public BuildingBlocks.Domain.Models.PaginationModel Pagination { get; set; } = new BuildingBlocks.Domain.Models.PaginationModel();
    public Filters.GetAddressFilter Filter { get; set; } = new Filters.GetAddressFilter();
}
