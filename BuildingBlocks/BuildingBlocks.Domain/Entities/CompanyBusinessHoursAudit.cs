using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class CompanyBusinessHoursAudit
{
    public Guid HistoryId { get; set; }

    public int? VersionId { get; set; }

    public int Id { get; set; }

    public int BusinessDayId { get; set; }

    public Guid CompanyId { get; set; }

    public TimeSpan? OpenTime { get; set; }

    public TimeSpan? CloseTime { get; set; }

    public bool? IsActive { get; set; }

    public bool? IsDeleted { get; set; }

    public DateTime? Created { get; set; }

    public Guid? CreatedBy { get; set; }

    public DateTime? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual BusinessDay? BusinessDay { get; set; }

}
