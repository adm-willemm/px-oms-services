using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class CRMCaseReporterType
{
    public int Id { get; set; }

    public string Code { get; set; } = null!;

    public string Description { get; set; } = null!;

    public int SortId { get; set; }

    public bool IsActive { get; set; }

    public bool IsDeleted { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual ICollection<CRMCaseClassificationReporterTypeChannel> CRMCaseClassificationReporterTypeChannels { get; } = new List<CRMCaseClassificationReporterTypeChannel>();

    public virtual ICollection<CRMCaseClassification> CRMCaseClassifications { get; } = new List<CRMCaseClassification>();

    public virtual ICollection<CRMCase> CRMCases { get; } = new List<CRMCase>();
}
