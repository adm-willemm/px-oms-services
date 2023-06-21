using System;
using System.Collections.Generic;

namespace OMS.WMS.Models.Entities;

public partial class CourierDriver
{
    public Guid Id { get; set; }

    public Guid CourierId { get; set; }

    public string IdCardScan { get; set; } = null!;

    public string VehicleLicenseScan { get; set; } = null!;

    public string CellNumber { get; set; } = null!;

    public bool HasFlags { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual Courier Courier { get; set; } = null!;

    public virtual ICollection<CourierWarehouse> CourierWarehouses { get; } = new List<CourierWarehouse>();
}
