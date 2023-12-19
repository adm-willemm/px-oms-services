using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class Device
{
    public Guid Id { get; set; }

    public Guid PersonId { get; set; }

    public Guid? WarehouseId { get; set; }

    public int DeviceStatusId { get; set; }

    public string SerialNo { get; set; } = null!;

    public string Brand { get; set; } = null!;

    public string DeviceName { get; set; } = null!;

    public string DeviceType { get; set; } = null!;

    public string YearClass { get; set; } = null!;

    public string Manufacturer { get; set; } = null!;

    public string ModelName { get; set; } = null!;

    public string BuildId { get; set; } = null!;

    public string OSName { get; set; } = null!;

    public string OSVersion { get; set; } = null!;

    public string IMEI_1 { get; set; } = null!;

    public string IMEI_2 { get; set; } = null!;

    public string StatusDescription { get; set; } = null!;

    public string push_token { get; set; } = null!;

    public bool IsDeleted { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual DeviceStatus DeviceStatus { get; set; } = null!;

    public virtual Person Person { get; set; } = null!;

    public virtual Warehouse? Warehouse { get; set; }
}
