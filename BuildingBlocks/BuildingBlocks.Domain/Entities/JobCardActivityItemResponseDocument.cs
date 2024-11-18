using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class JobCardActivityItemResponseDocument
{
    public Guid Id { get; set; }

    public Guid JobCardActivityItemResponseId { get; set; }

    public Guid DocumentId { get; set; }

    public Guid ReferenceNo { get; set; }

    public bool IsActive { get; set; }

    public bool IsDeleted { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual Document Document { get; set; } = null!;

    public virtual JobCardActivityItemResponse JobCardActivityItemResponse { get; set; } = null!;
}
