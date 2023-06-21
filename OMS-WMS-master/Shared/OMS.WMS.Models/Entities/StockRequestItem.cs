using System;
using System.Collections.Generic;

namespace OMS.WMS.Models.Entities;

public partial class StockRequestItem
{
    public Guid Id { get; set; }

    public Guid StockRequestId { get; set; }

    public Guid ProductId { get; set; }

    public int StockRequestStatusId { get; set; }

    public int StockRequestReasonId { get; set; }

    public string StockRequestReasonOther { get; set; } = null!;

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual Product Product { get; set; } = null!;

    public virtual StockRequest StockRequest { get; set; } = null!;

    public virtual StockRequestReason StockRequestReason { get; set; } = null!;

    public virtual StockRequestStatus StockRequestStatus { get; set; } = null!;
}
