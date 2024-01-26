using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class ApprovalPerson
{
    public Guid Id { get; set; }

    public Guid ApprovalId { get; set; }

    public Guid PersonId { get; set; }

    public Guid WarehouseID { get; set; }

    public int Weight { get; set; }

    public bool IsDeleted { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual Approval Approval { get; set; } = null!;

    public virtual Person Person { get; set; } = null!;

    public virtual Warehouse Warehouse { get; set; } = null!;
}
