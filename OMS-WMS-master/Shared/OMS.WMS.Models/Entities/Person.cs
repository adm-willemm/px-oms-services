using System;
using System.Collections.Generic;

namespace OMS.WMS.Models.Entities;

public partial class Person
{
    public Guid Id { get; set; }

    public int TitleId { get; set; }

    public int? GenderId { get; set; }

    public string FirstName { get; set; } = null!;

    public string Surname { get; set; } = null!;

    public string? HashedIDNumber { get; set; }

    public string? HashedPassportNo { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }
}
