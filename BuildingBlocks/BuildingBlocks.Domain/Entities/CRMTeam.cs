using BuildingBlocks.Domain.Entities.CaseEntities;
using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class CRMTeam
{
    public Guid Id { get; set; }

    public string Description { get; set; } = null!;

    public bool IsDeleted { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual ICollection<CRMCaseAssignedToTeam> CRMCaseAssignedToTeams { get; } = new List<CRMCaseAssignedToTeam>();

    public virtual ICollection<Person> People { get; } = new List<Person>();
}
