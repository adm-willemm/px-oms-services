using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class BusinessDay
{
    public int Id { get; set; }

    public string Day { get; set; } = null!;

    public bool? IsActive { get; set; }

    public bool? IsDeleted { get; set; }

    public DateTime? Created { get; set; }

    public Guid? CreatedBy { get; set; }

    public DateTime? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual ICollection<CompanyBusinessHour> CompanyBusinessHours { get; } = new List<CompanyBusinessHour>();
}
