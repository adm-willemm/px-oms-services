using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class ApprovalConfig
{
    public Guid Id { get; set; }

    public Guid ApprovalId { get; set; }

    public bool IsDeleted { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual Approval Approval { get; set; } = null!;
}
