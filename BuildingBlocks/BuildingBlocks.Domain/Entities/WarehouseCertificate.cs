using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class WarehouseCertificate
{
    public Guid Id { get; set; }

    public Guid WarehouseId { get; set; }

    public byte[] CertContent { get; set; } = null!;

    public string FriendlyName { get; set; } = null!;

    public string Thumbprint { get; set; } = null!;

    public DateTime ValidFrom { get; set; }

    public DateTime ValidTo { get; set; }

    public bool IsDeleted { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual Warehouse Warehouse { get; set; } = null!;
}
