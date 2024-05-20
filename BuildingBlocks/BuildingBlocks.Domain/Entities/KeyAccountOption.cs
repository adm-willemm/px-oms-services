using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class KeyAccountOption
{
    public int Id { get; set; }

    public string Code { get; set; } = null!;

    public string? Description { get; set; }

    public DateTime Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTime? Modied { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual ICollection<Company> Companies { get; } = new List<Company>();
}
