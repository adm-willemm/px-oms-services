using System;
using System.Collections.Generic;

namespace OMS.WMS.Models.Entities;

public partial class CRMTeam
{
    public Guid Id { get; set; }

    public string? Description { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual ICollection<CRMCaseAssignedToTeam> CRMCaseAssignedToTeams { get; } = new List<CRMCaseAssignedToTeam>();

    public virtual ICollection<User> Users { get; } = new List<User>();
}
