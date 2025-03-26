using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class VehicleRepair
{
    public Guid Id { get; set; }

    public Guid VehicleId { get; set; }

    public DateTimeOffset RepairDate { get; set; }

    public TimeSpan RepairTime { get; set; }

    public decimal RepairCost { get; set; }

    public Guid Supplier { get; set; }

    public Guid DriverId { get; set; }

    public int VehicleODOReading { get; set; }

    public string RepairsDone { get; set; } = null!;

    public virtual Person Driver { get; set; } = null!;

    public virtual Vehicle Vehicle { get; set; } = null!;
}
