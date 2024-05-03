using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class ContactDetailAudit
{
    public Guid HistoryId { get; set; }

    public int? VersionId { get; set; }

    public Guid Id { get; set; }

    public int ContactDetailTypeId { get; set; }

    public Guid? CompanyId { get; set; }

    public Guid? PersonId { get; set; }

    public int? ContactTypeId { get; set; }

    public string ContactValue { get; set; } = null!;

    public bool IsDeleted { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public bool IsPrimary { get; set; }
}
