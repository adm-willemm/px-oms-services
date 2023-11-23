using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class Device
{
    public Guid Id { get; set; }

    public Guid CompanyId { get; set; }

    public int DeviceStatusId { get; set; }

    public int DeviceTypeId { get; set; }

    public string SerialNo { get; set; } = null!;

    public string Make { get; set; } = null!;

    public string Model { get; set; } = null!;

    public string IMEI_1 { get; set; } = null!;

    public string IMEI_2 { get; set; } = null!;

    public string? AppVersion { get; set; }

    public string PlatformVersion { get; set; } = null!;

    public bool IsDeleted { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual DeviceStatus DeviceStatus { get; set; } = null!;

    public virtual DeviceType DeviceType { get; set; } = null!;

    public virtual ICollection<DeviceUser> DeviceUsers { get; } = new List<DeviceUser>();
}
