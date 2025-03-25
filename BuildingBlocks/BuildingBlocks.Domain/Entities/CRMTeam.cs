using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class CRMTeam
{
    public Guid Id { get; set; }

    public string Description { get; set; } = null!;

    public string? Email { get; set; }

    public bool IsDeleted { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual ICollection<CRMCaseAssignedToTeam> CRMCaseAssignedToTeams { get; } = new List<CRMCaseAssignedToTeam>();

    public virtual ICollection<CRMCaseChannel> CRMCaseChannels { get; } = new List<CRMCaseChannel>();

    public virtual ICollection<DailyStartEndTime> DailyStartEndTimes { get; } = new List<DailyStartEndTime>();

    public virtual ICollection<StockAudit> StockAudits { get; } = new List<StockAudit>();

    public virtual ICollection<Person> People { get; } = new List<Person>();
}
