using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class ContactDetail
{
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

    public virtual Company? Company { get; set; }

    public virtual ContactDetailType ContactDetailType { get; set; } = null!;

    public virtual ContactType? ContactType { get; set; }

    public virtual Person? Person { get; set; }
}
