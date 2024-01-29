

namespace OMS.WMS.Person.Data.Requests;

public class GetContactDetailsRequest
{
    public BuildingBlocks.Domain.Models.PaginationModel Pagination { get; set; } = new BuildingBlocks.Domain.Models.PaginationModel();
    public Filters.GetContactsDetailsFilter Filter { get; set; } = new Filters.GetContactsDetailsFilter();
}
