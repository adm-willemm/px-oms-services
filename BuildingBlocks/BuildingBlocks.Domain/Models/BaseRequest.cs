namespace BuildingBlocks.Domain.Models;

public class BaseRequest
{
    public PaginationModel Pagination { get; set; } = new PaginationModel();
    public BaseFilter Filter { get; set; } = new BaseFilter();
}
