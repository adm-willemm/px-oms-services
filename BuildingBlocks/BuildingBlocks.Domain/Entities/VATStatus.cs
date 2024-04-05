using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class VATStatus
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public DateTime Created { get; set; }

    public Guid CreatedBy { get; set; }
}
