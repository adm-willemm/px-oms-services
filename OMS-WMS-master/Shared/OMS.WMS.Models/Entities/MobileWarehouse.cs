using System;
using System.Collections.Generic;

namespace OMS.WMS.Models.Entities;

public partial class MobileWarehouse
{
    public Guid WarehouseId { get; set; }

    public Guid DeviceId { get; set; }

    public Guid UserId { get; set; }

    public string VehicleRegistration { get; set; } = null!;

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual Device Device { get; set; } = null!;

    public virtual User User { get; set; } = null!;

    public virtual Warehouse Warehouse { get; set; } = null!;
}
