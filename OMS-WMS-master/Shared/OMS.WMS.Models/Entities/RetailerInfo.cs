using System;
using System.Collections.Generic;

namespace OMS.WMS.Models.Entities;

public partial class RetailerInfo
{
    public Guid RetailerId { get; set; }

    public string CashingType { get; set; } = null!;

    public string CommissionClass { get; set; } = null!;

    public string FinancialClass { get; set; } = null!;

    public string B2BChannelId { get; set; } = null!;

    public string BusinessType { get; set; } = null!;

    public DateTimeOffset? ContractExpiryDate { get; set; }

    public string? ChainStoreNumber { get; set; }

    public bool IsAutoCash { get; set; }

    public bool IsVatRegistered { get; set; }

    public string VatRegNumber { get; set; } = null!;

    public string TaxName { get; set; } = null!;

    public virtual Retailer Retailer { get; set; } = null!;
}
