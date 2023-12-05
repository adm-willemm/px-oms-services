using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class ContactDetail
{
    public Guid Id { get; set; }

    public int ContactDetailTypeId { get; set; }

    public string ContactValue { get; set; } = null!;

    public bool IsDeleted { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual ContactDetailType ContactDetailType { get; set; } = null!;

    public virtual ICollection<PersonContactDetail> PersonContactDetails { get; } = new List<PersonContactDetail>();

    public virtual ICollection<Company> Companies { get; } = new List<Company>();
}
