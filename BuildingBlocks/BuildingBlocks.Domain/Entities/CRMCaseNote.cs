using System;
using System.Collections.Generic;
using BuildingBlocks.Domain.Entities.CaseEntities;

namespace BuildingBlocks.Domain.Entities;

public partial class CRMCaseNote
{
    public Guid Id { get; set; }

    public Guid CRMCaseId { get; set; }

    public string Description { get; set; } = null!;

    public bool IsDeleted { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual CRMCase CRMCase { get; set; } = null!;
}
