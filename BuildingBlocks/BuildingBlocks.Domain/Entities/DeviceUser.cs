using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class DeviceUser
{
    public Guid DeviceId { get; set; }

    public Guid PersonId { get; set; }

    public int DeviceStatusId { get; set; }

    public virtual Device Device { get; set; } = null!;

    public virtual DeviceStatus DeviceStatus { get; set; } = null!;

    public virtual Person Person { get; set; } = null!;
}
