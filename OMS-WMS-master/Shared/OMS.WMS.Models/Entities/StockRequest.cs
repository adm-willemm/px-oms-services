using System;
using System.Collections.Generic;

namespace OMS.WMS.Models.Entities;

public partial class StockRequest
{
    public Guid Id { get; set; }

    public Guid WarehouseId { get; set; }

    public Guid RequestedBy { get; set; }

    public DateTimeOffset RequestDate { get; set; }

    public int StockRequestStatusId { get; set; }

    public int StockRequestReasonId { get; set; }

    public string StockRequestReasonOther { get; set; } = null!;

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual ICollection<StockRequestItem> StockRequestItems { get; } = new List<StockRequestItem>();

    public virtual StockRequestReason StockRequestReason { get; set; } = null!;

    public virtual StockRequestStatus StockRequestStatus { get; set; } = null!;
}
