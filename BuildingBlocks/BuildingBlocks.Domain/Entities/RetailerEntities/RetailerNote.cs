using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities.RetailerEntities;

public partial class RetailerNote
{
    public Guid Id { get; set; }

    public Guid RetailerId { get; set; }

    public string Description { get; set; } = null!;

    public bool IsDeleted { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual RetailerProfile Retailer { get; set; } = null!;
}
