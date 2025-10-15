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

    public Guid SupplierId { get; set; }

    public string? SupplierOtherName { get; set; }

    public Guid DriverId { get; set; }

    public int VehicleODOReading { get; set; }

    public string RepairsDone { get; set; } = null!;

    public bool? IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual Person Driver { get; set; } = null!;

    public virtual Company Supplier { get; set; } = null!;

    public virtual Vehicle Vehicle { get; set; } = null!;
}
