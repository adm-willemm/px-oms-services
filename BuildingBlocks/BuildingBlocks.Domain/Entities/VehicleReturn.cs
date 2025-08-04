using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class VehicleReturn
{
    public Guid Id { get; set; }

    public Guid AllocationId { get; set; }

    public DateTimeOffset ReturnDate { get; set; }

    public TimeSpan ReturnTime { get; set; }

    public int ODOReturnKm { get; set; }

    public string? Comment { get; set; }

    public bool? IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual VehicleAllocation Allocation { get; set; } = null!;
}
