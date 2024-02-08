using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class CallCycleRoute
{
    public Guid Id { get; set; }

    public Guid CallCycleId { get; set; }

    public DateTime RouteDate { get; set; }

    public int RouteNo { get; set; }
}
