using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class CompanyDocumentAudit
{
    public Guid HistoryId { get; set; }

    public int? VersionId { get; set; }

    public Guid CompanyId { get; set; }

    public Guid DocumentId { get; set; }

    public Guid ReferenceNo { get; set; }

    public bool IsDeleted { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }
}
