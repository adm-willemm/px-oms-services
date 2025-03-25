using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class StockAuditItem
{
    public Guid Id { get; set; }

    public Guid StockAuditId { get; set; }

    public Guid ProductId { get; set; }

    public string? SerialNumber { get; set; }

    public int Quantity { get; set; }

    public Guid? ModifiedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset Created { get; set; }

    public virtual Product Product { get; set; } = null!;

    public virtual StockAudit StockAudit { get; set; } = null!;
}
