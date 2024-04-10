using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class BusinessHour
{
    public int Id { get; set; }

    public TimeSpan OpenTime { get; set; }

    public TimeSpan CloseTime { get; set; }

    public DateTime? Created { get; set; }

    public Guid? CreatedBy { get; set; }

    public DateTime? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual ICollection<CompanyBusinessHour> CompanyBusinessHours { get; } = new List<CompanyBusinessHour>();
}
