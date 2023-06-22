using System;
using System.Collections.Generic;

namespace OMS.WMS.Models.Entities;

public partial class CRMCaseAssignedToUser
{
    public Guid CRMCaseId { get; set; }

    public Guid PersonId { get; set; }

    public virtual CRMCase CRMCase { get; set; } = null!;

    public virtual Person Person { get; set; } = null!;
}
