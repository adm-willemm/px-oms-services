using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities.CaseEntities;

public partial class CRMCaseAssignedToUser
{
    public Guid CRMCaseId { get; set; }

    public Guid PersonId { get; set; }

    public virtual CRMCase CRMCase { get; set; } = null!;

    public virtual Person Person { get; set; } = null!;
}
