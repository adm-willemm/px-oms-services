
namespace BuildingBlocks.Domain.Models.Request;

public class GetMagisterialDistrictsRequest
{
    public PaginationModel Pagination { get; set; } = new PaginationModel();
    public Filters.GetMagisterialDistrictsFilter Filter { get; set; } = new Filters.GetMagisterialDistrictsFilter();
}
