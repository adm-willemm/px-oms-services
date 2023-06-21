using System;
using System.Collections.Generic;

namespace OMS.WMS.Models.Entities;

public partial class CRMCaseAssignedToUser
{
    public Guid CRMCaseId { get; set; }

    public Guid UserId { get; set; }

    public virtual CRMCase CRMCase { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
