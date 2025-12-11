using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class vwFleetManagement
{
    public Guid Id { get; set; }

    public int Type { get; set; }

    public string DriverFirstName { get; set; } = null!;

    public string DriverSurname { get; set; } = null!;

    public string Driver { get; set; } = null!;

    public string VehicleMake { get; set; } = null!;

    public string VehicleModel { get; set; } = null!;

    public string VehicleRegistrationNumber { get; set; } = null!;

    public string Vehicle { get; set; } = null!;

    public string? FleetType { get; set; }

    public string? Region { get; set; }

    public decimal? RepairCost { get; set; }

    public DateTimeOffset? RepairDate { get; set; }

    public string? FuelType { get; set; }

    public decimal? PurchasePrice { get; set; }

    public DateTimeOffset? PurchaseDate { get; set; }

    public DateTimeOffset? AllocationDate { get; set; }

    public TimeSpan? AllocationTime { get; set; }

    public DateTimeOffset? ReturnDate { get; set; }

    public TimeSpan? ReturnTime { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public string CreatedBy { get; set; } = null!;

    public Guid DriverId { get; set; }

    public Guid VehicleId { get; set; }

    public int? FleetTypeId { get; set; }

    public Guid? RegionId { get; set; }

    public int? FuelTypeId { get; set; }

    public bool IsActive { get; set; }

    public string TypeDescription { get; set; } = null!;

    public TimeSpan? Time { get; set; }

    public DateTimeOffset TransactionDate { get; set; }

    public Guid? VehicleFuelSlipDocumentId { get; set; }
}
