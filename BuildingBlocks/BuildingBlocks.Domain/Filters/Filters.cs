
namespace BuildingBlocks.Domain.Filters;

public class GetStockTicketsFilter
{
    public int? StockTicketTypeId { get; set; } = null;
    public int? StockTicketStatusId { get; set; } = null;
    public bool? IsActive { get; set; } = null;
    public string TryMatch { get; set; } = "";
    public string Description { get; set; } = "";

    public string TrackingNo { get; set; } = "";

    public string TicketNo { get; set; } = "";

    public bool MustApplyFilter()
    {
        return
            this.StockTicketTypeId.HasValue && (this.StockTicketTypeId.Value != null) ||
            this.StockTicketStatusId.HasValue && (this.StockTicketStatusId.Value != null) ||
            this.IsActive.HasValue ||
            !string.IsNullOrEmpty(this.TryMatch) ||
            !string.IsNullOrEmpty(this.TrackingNo) ||
            !string.IsNullOrEmpty(this.Description) ||
            !string.IsNullOrEmpty(this.TicketNo);
    }
}
