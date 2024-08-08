using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace BuildingBlocks.Domain.Entities;

public partial class JobCardAudit
{
    public Guid HistoryId { get; set; }

    public int? VersionId { get; set; }

    public Guid Id { get; set; }

    public Guid CRMCaseId { get; set; }

    public int JobCardTypeId { get; set; }

    public int CurrentStatusId { get; set; }

    public Guid? AssignedToId { get; set; }

    public bool IsDeleted { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual Person? AssignedTo { get; set; }

    //public virtual JobCardStatus? CurrentStatus { get; set; }
 

}
