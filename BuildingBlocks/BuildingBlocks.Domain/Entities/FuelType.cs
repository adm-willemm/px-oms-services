using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class FuelType
{
    public int Id { get; set; }

    public string Code { get; set; } = null!;

    public string? Description { get; set; }

    public int? SortId { get; set; }

    public bool? IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual ICollection<VehicleFuel> VehicleFuels { get; } = new List<VehicleFuel>();

    public virtual ICollection<Vehicle> Vehicles { get; } = new List<Vehicle>();
}
