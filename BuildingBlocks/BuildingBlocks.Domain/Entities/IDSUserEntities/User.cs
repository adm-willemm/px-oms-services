using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities.IDSUserEntities;

public partial class User
{
    public Guid PersonId { get; set; }

    public int UserTypeId { get; set; }

    public double ApprovalWeight { get; set; }

    public string CellNo { get; set; } = null!;

    public string EMail { get; set; } = null!;

    public bool IsDeleted { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual Person Person { get; set; } = null!;

    public virtual UserType UserType { get; set; } = null!;
}
