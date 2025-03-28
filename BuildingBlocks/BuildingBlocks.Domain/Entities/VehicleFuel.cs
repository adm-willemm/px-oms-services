using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class VehicleFuel
{
    public Guid Id { get; set; }

    public Guid VehicleId { get; set; }

    public DateTimeOffset PurchaseDate { get; set; }

    public TimeSpan PurchaseTime { get; set; }

    public decimal PurchasePrice { get; set; }

    public int FuelTypeId { get; set; }

    public decimal PurchaseQuantity { get; set; }

    public Guid SupplierId { get; set; }

    public Guid DriverId { get; set; }

    public int VehicleODOReading { get; set; }

    public string? Comments { get; set; }

    public virtual Person Driver { get; set; } = null!;

    public virtual FuelType FuelType { get; set; } = null!;

    public virtual Company Supplier { get; set; } = null!;

    public virtual Vehicle Vehicle { get; set; } = null!;
}
