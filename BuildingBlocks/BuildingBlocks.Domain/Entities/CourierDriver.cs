using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class CourierDriver
{
    public Guid CourierId { get; set; }

    public Guid WarehouseId { get; set; }

    public Guid PersonId { get; set; }

    public string IdCardScan { get; set; } = null!;

    public string CellNumber { get; set; } = null!;

    public bool IsDeleted { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual Company Courier { get; set; } = null!;

    public virtual Person Person { get; set; } = null!;

    public virtual Warehouse Warehouse { get; set; } = null!;
}
