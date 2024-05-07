using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class ExportHistory
{
    public decimal Id { get; set; }

    public Guid CompanyId { get; set; }

    public DateTime? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public DateTime Created { get; set; }

    public Guid? CreatedBy { get; set; }
}
