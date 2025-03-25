
namespace BuildingBlocks.Domain.Models.Request;

public class GetPersonsRequest
{
    public PaginationModel Pagination { get; set; } = new PaginationModel();
    public Filters.GetPersonsFilter Filter { get; set; } = new Filters.GetPersonsFilter();
}
