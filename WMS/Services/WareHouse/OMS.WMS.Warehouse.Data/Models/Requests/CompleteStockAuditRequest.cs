
using System.Text.Json.Serialization;

namespace OMS.WMS.Warehouse.Domain.Models.Requests;

public class CompleteStockAuditRequest
{
    public Guid CurrentUserId { get; set; }
    public Guid StockAuditId { get; set; }

    public int? ODOReading { get; set; }

    public Guid? AssignedToId { get; set; }

    public string? GPSCoOrdinates { get; set; }

    public string? Note { get; set; }

    public DateTimeOffset Created { get; set; } = DateTimeOffset.Now;
}
