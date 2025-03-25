using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class EmailLog
{
    public Guid Id { get; set; }

    public string EmailBody { get; set; } = null!;

    public string From { get; set; } = null!;

    public string? To { get; set; }

    public string? CC { get; set; }

    public string? Subject { get; set; }

    public string? Status { get; set; }

    public string? Template { get; set; }
}
