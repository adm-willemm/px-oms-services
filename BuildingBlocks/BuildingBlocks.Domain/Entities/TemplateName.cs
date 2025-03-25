using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class TemplateName
{
    public int Id { get; set; }

    public string? Code { get; set; }

    public string? Description { get; set; }

    public bool IsActive { get; set; }

    public bool IsDeleted { get; set; }

    public DateTime Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTime? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual ICollection<RetailerTeller> RetailerTellers { get; } = new List<RetailerTeller>();

    public virtual ICollection<RetailerTerminal> RetailerTerminals { get; } = new List<RetailerTerminal>();
}
