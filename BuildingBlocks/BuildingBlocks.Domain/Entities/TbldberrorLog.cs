using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class TbldberrorLog
{
    public int DbErrorId { get; set; }

    public int DbErrorNumber { get; set; }

    public string? DbErrorMsg { get; set; }

    public DateTime DbErrorDate { get; set; }

    public string? DbErrorLocation { get; set; }
}
