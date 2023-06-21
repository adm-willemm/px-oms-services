using System;
using System.Collections.Generic;

namespace OMS.WMS.Models.Entities;

public partial class RetailerTerminal
{
    public Guid Id { get; set; }

    public Guid RetailerId { get; set; }

    public Guid? RetailerTellerId { get; set; }

    public string TerminalNumber { get; set; } = null!;

    public string DeviceType { get; set; } = null!;

    public string TemplateName { get; set; } = null!;

    public int DeviceStatusId { get; set; }

    public string FinancialClass { get; set; } = null!;

    public string CommisionClass { get; set; } = null!;

    public DateTimeOffset? ActivationDate { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual Retailer Retailer { get; set; } = null!;
}
