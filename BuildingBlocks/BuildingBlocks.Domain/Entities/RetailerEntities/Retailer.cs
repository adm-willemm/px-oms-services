using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities.RetailerEntities;

public partial class Retailer
{
    public Guid Id { get; set; }

    public Guid? ParentRetailerId { get; set; }

    public string RetailerId { get; set; } = null!;

    public string? Code { get; set; }

    public string RetailerName { get; set; } = null!;

    public string TradingAs { get; set; } = null!;

    public Guid? RegionId { get; set; }

    public int? CompanyTypeId { get; set; }

    public int? PaymentTypeId { get; set; }

    public int? StoreTypeId { get; set; }

    public int? FinancialClassId { get; set; }

    public int? RetailerTypeId { get; set; }

    public int? RetailerStatusId { get; set; }

    public Guid? BillToRetailerId { get; set; }

    public string CKRegNo { get; set; } = null!;

    public string? RefCompanyId { get; set; }

    public bool IsDeleted { get; set; }

    public bool IsExported { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual ICollection<Retailer> InverseParentRetailer { get; } = new List<Retailer>();

    public virtual Retailer? ParentRetailer { get; set; }

    public virtual RetailerInfo? RetailerInfo { get; set; }
}
