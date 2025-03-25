using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class CallCycle
{
    public Guid Id { get; set; }

    public int CycleNo { get; set; }

    public string Description { get; set; } = null!;

    public DateTime FromDate { get; set; }

    public DateTime ToDate { get; set; }

    public bool IsComplete { get; set; }

    public bool IncludeWeekend { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }
}
