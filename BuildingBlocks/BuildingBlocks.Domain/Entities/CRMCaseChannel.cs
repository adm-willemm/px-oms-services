using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class CRMCaseChannel
{
    public int Id { get; set; }

    public string Code { get; set; } = null!;

    public string Description { get; set; } = null!;

    public int SortId { get; set; }

    public string ViewTemplate { get; set; } = null!;

    public Guid? DefaultCRMTeamId { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual ICollection<CRMCaseCategory> CRMCaseCategories { get; } = new List<CRMCaseCategory>();

    public virtual ICollection<CRMCaseClassificationChannelCategory> CRMCaseClassificationChannelCategories { get; } = new List<CRMCaseClassificationChannelCategory>();

    public virtual ICollection<CRMCaseClassificationReporterTypeChannel> CRMCaseClassificationReporterTypeChannels { get; } = new List<CRMCaseClassificationReporterTypeChannel>();

    public virtual ICollection<CRMCaseClassification> CRMCaseClassifications { get; } = new List<CRMCaseClassification>();

    public virtual ICollection<CRMCase> CRMCases { get; } = new List<CRMCase>();

    public virtual CRMTeam? DefaultCRMTeam { get; set; }
}
