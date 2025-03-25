using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class CRMCaseClassificationReporterTypeChannel
{
    public int ReporterTypeId { get; set; }

    public int ChannelId { get; set; }

    public bool IsActive { get; set; }

    public bool IsDeleted { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual CRMCaseChannel Channel { get; set; } = null!;

    public virtual CRMCaseReporterType ReporterType { get; set; } = null!;
}
