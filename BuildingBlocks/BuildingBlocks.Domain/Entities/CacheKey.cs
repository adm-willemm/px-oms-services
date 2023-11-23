using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class CacheKey
{
    public Guid Id { get; set; }

    public bool IsActive { get; set; }

    public string KeyName { get; set; } = null!;

    public string KeyValue { get; set; } = null!;

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }
}
