using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class CompanyStatusChange
{
    public int Id { get; set; }

    public Guid CompanyId { get; set; }

    public int CompanyStatusId { get; set; }

    public int SortId { get; set; }

    public bool IsDeleted { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual CompanyStatus CompanyStatus { get; set; } = null!;
}
