
namespace OMS.WMS.StockTicket.Data.Models.Requests;

public class GetStockTicketItemsRequest
{
    public BuildingBlocks.Domain.Models.PaginationModel Pagination { get; set; } = new BuildingBlocks.Domain.Models.PaginationModel();
    public BuildingBlocks.Domain.Filters.GetStockTicketItemsFilter Filter { get; set; } = new BuildingBlocks.Domain.Filters.GetStockTicketItemsFilter();
}
