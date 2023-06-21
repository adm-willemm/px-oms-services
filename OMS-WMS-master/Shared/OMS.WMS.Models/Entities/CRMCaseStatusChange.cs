using System;
using System.Collections.Generic;

namespace OMS.WMS.Models.Entities;

public partial class CRMCaseStatusChange
{
    public Guid Id { get; set; }

    public Guid CRMCaseId { get; set; }

    public int? CRMCaseStatusId { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual CRMCase CRMCase { get; set; } = null!;

    public virtual CRMCaseStatus? CRMCaseStatus { get; set; }
}
