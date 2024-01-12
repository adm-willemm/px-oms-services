using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class RetailerMaster
{
    public long RetailerId { get; set; }

    public Guid CompanyId { get; set; }

    public DateTime Created { get; set; }
}
