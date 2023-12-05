using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class PhotoTag
{
    public Guid Id { get; set; }

    public Guid PhotoId { get; set; }

    public string Tag { get; set; } = null!;

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual Photo Photo { get; set; } = null!;
}
