using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class Vehicle
{
    public Guid Id { get; set; }

    public string Make { get; set; } = null!;

    public string Model { get; set; } = null!;

    public string RegistrationNumber { get; set; } = null!;

    public int FleetTypeId { get; set; }

    public string VINNumber { get; set; } = null!;

    public DateTimeOffset LicenceDiscExpiryDate { get; set; }

    public int FuelTypeId { get; set; }

    public DateTimeOffset PurchaseDate { get; set; }

    public decimal PurchasePrice { get; set; }

    public Guid SupplierId { get; set; }

    public string? SupplierOtherName { get; set; }

    public int VehicleStatusId { get; set; }

    public DateTimeOffset WarrantyExpiryDate { get; set; }

    public string ServiceRequirements { get; set; } = null!;

    public string? Comments { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public bool IsDeleted { get; set; }

    public virtual FleetType FleetType { get; set; } = null!;

    public virtual FuelType FuelType { get; set; } = null!;

    public virtual Company Supplier { get; set; } = null!;

    public virtual ICollection<VehicleAllocation> VehicleAllocations { get; } = new List<VehicleAllocation>();

    public virtual ICollection<VehicleFuel> VehicleFuels { get; } = new List<VehicleFuel>();

    public virtual ICollection<VehicleRepair> VehicleRepairs { get; } = new List<VehicleRepair>();

    public virtual VehicleStatus VehicleStatus { get; set; } = null!;
}
