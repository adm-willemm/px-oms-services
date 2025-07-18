using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class VehicleAllocation
{
    public Guid Id { get; set; }

    public Guid VehicleId { get; set; }

    public Guid RegionId { get; set; }

    public DateTimeOffset AllocationDate { get; set; }

    public TimeSpan? AllocationTime { get; set; }

    public Guid DriverId { get; set; }

    public int VehicleODOReading { get; set; }

    public int FleetTypeId { get; set; }

    public string? Comments { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public bool? IsActive { get; set; }

    public virtual Person Driver { get; set; } = null!;

    public virtual FleetType FleetType { get; set; } = null!;

    public virtual Region Region { get; set; } = null!;

    public virtual Vehicle Vehicle { get; set; } = null!;

    public virtual ICollection<VehicleReturn> VehicleReturns { get; } = new List<VehicleReturn>();
}
