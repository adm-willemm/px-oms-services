using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class CRMCaseClassification
{
    public int CaseReporterTypeId { get; set; }

    public int CaseRequestTypeId { get; set; }

    public int CaseCategoryId { get; set; }

    public int CaseChannelId { get; set; }

    public bool CreateJobCard { get; set; }

    public int? JobCardTypeId { get; set; }

    public bool IsActive { get; set; }

    public bool IsDeleted { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual CRMCaseCategory CaseCategory { get; set; } = null!;

    public virtual CRMCaseChannel CaseChannel { get; set; } = null!;

    public virtual CRMCaseReporterType CaseReporterType { get; set; } = null!;

    public virtual CRMCaseRequestType CaseRequestType { get; set; } = null!;

    public virtual JobCardType? JobCardType { get; set; }
}
