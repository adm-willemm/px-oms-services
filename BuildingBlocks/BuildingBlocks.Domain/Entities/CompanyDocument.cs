using BuildingBlocks.Domain.Entities.UtilitiesEntities.DocumentEntities;
using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class CompanyDocument
{
    public Guid CompanyId { get; set; }

    public Guid DocumentId { get; set; }

    public Guid ReferenceNo { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual Document Document { get; set; } = null!;
}
