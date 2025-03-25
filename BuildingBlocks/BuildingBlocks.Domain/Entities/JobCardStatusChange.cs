using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class JobCardStatusChange
{
    public int Id { get; set; }

    public Guid JobCardId { get; set; }

    public int JobCardStatusId { get; set; }

    public int? ODOReading { get; set; }

    public string? GPSCoOrdinates { get; set; }

    public int SortId { get; set; }

    public bool IsActive { get; set; }

    public string? Comment { get; set; }

    public Guid? AssignedToId { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual Person? AssignedTo { get; set; }

    public virtual JobCard JobCard { get; set; } = null!;

    public virtual JobCardStatus JobCardStatus { get; set; } = null!;
}
