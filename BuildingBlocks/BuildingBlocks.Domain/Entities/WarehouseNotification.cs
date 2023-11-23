using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class WarehouseNotification
{
    public Guid Id { get; set; }

    public int EventTypeId { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual EventType EventType { get; set; } = null!;
}
