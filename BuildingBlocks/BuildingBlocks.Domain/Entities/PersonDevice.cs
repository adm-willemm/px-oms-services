using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class PersonDevice
{
    public Guid PersonId { get; set; }

    public Guid DeviceId { get; set; }

    public Guid WarehouseId { get; set; }

    public Guid ids_usr_sub { get; set; }

    public Guid push_token { get; set; }

    public virtual Device Device { get; set; } = null!;

    public virtual Person Person { get; set; } = null!;

    public virtual Warehouse Warehouse { get; set; } = null!;
}
