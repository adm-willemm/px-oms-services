using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class CompanyBusinessHour
{
    public int Id { get; set; }

    public int BusinessHourId { get; set; }

    public int BusinessDayId { get; set; }

    public Guid CompanyId { get; set; }

    public DateTime? Created { get; set; }

    public Guid? CreatedBy { get; set; }

    public DateTime? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual BusinessDay BusinessDay { get; set; } = null!;

    public virtual BusinessHour BusinessHour { get; set; } = null!;

    public virtual Company Company { get; set; } = null!;
}
