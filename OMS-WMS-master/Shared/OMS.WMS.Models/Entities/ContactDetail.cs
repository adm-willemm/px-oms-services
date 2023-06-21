using System;
using System.Collections.Generic;

namespace OMS.WMS.Models.Entities;

public partial class ContactDetail
{
    public Guid Id { get; set; }

    public Guid ContactPersonId { get; set; }

    public int ContactDetailTypeId { get; set; }

    public string ContactValue { get; set; } = null!;

    public bool IsPrimary { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual ContactDetailType ContactDetailType { get; set; } = null!;

    public virtual ContactPerson ContactPerson { get; set; } = null!;
}
