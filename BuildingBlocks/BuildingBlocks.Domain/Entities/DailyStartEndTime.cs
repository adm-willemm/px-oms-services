using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class DailyStartEndTime
{
    public Guid Id { get; set; }

    public Guid PersonId { get; set; }

    public Guid RegionId { get; set; }

    public Guid? CRMTeamId { get; set; }

    public string VehicleRegNo { get; set; } = null!;

    public DateTime CurrentDate { get; set; }

    public TimeSpan StartTime { get; set; }

    public TimeSpan? EndTime { get; set; }

    public bool IsDeleted { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual CRMTeam? CRMTeam { get; set; }

    public virtual Person Person { get; set; } = null!;

    public virtual Region Region { get; set; } = null!;
}
