using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class CRMCaseAssignedToTeam
{
    public Guid CRMCaseId { get; set; }

    public Guid CRMTeamId { get; set; }

    public DateTimeOffset? Created { get; set; }

    public virtual CRMCase CRMCase { get; set; } = null!;

    public virtual CRMTeam CRMTeam { get; set; } = null!;
}
