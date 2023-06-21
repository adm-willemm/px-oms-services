using System;
using System.Collections.Generic;

namespace OMS.WMS.Models.Entities;

public partial class Device
{
    public Guid Id { get; set; }

    public int DeviceStatusId { get; set; }

    public string MakeModel { get; set; } = null!;

    public string SerialNo { get; set; } = null!;

    public string PlatformVersion { get; set; } = null!;

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual DeviceStatus DeviceStatus { get; set; } = null!;

    public virtual ICollection<MobileWarehouse> MobileWarehouses { get; } = new List<MobileWarehouse>();

    public virtual ICollection<User> Users { get; } = new List<User>();
}
