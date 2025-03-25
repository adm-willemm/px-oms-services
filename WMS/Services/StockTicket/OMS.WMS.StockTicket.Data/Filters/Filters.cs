namespace OMS.WMS.StockTicket.Data.Filters
{
    public class GetStockTicketFilter
    {
        public Guid? StockTicketId { get; set; } = Guid.Empty;
        public bool? IsActive { get; set; } = null;
        public string? TrackingNumber { get; set; } = null;
        public string TicketNumber { get; set; } = "";       

        public bool MustApplyFilter()
        {
            return
                this.StockTicketId.HasValue && (this.StockTicketId.Value != Guid.Empty) ||
                this.IsActive.HasValue ||                
                !string.IsNullOrEmpty(this.TrackingNumber) ||
                !string.IsNullOrEmpty(this.TicketNumber);
        }
    }
}