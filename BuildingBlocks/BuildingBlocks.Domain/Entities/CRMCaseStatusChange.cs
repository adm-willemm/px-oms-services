using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class CRMCaseStatusChange
{
    public int Id { get; set; }

    public Guid CRMCaseId { get; set; }

    public int CRMCaseStatusId { get; set; }

    public Guid? AssignedToUserId { get; set; }

    public string? Comment { get; set; }

    public int SortId { get; set; }

    public bool IsDeleted { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual Person? AssignedToUser { get; set; }

    public virtual CRMCase CRMCase { get; set; } = null!;

    public virtual CRMCaseStatus CRMCaseStatus { get; set; } = null!;

    public virtual vw_IDS_Person? ActionedByPerson { get; set; }
}
