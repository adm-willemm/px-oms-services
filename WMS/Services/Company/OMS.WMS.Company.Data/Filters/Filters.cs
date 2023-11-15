
using BuildingBlocks.Domain.Enums;

namespace OMS.WMS.Company.Data.Filters;

public class GetCompaniesFilter
{
    public Guid? CompanyId { get; set; } = Guid.Empty;
    public bool? IsActive { get; set; } = null;
    public string TryMatch { get; set; } = "";
    public int? ContextId { get; set; } = null;

    public string TradingAs { get; set; } = "";
    public string CompanyName { get; set; } = "";
    public string BusinessCategory { get; set; }
    public string CKRegNo { get; set; } = "";
    public string VatRegNumber { get; set; } = "";
    public string RetailerId { get; set; } = "";

    public bool MustApplyFilter()
    {
        return
            this.CompanyId.HasValue && (this.CompanyId.Value != Guid.Empty) ||
            this.IsActive.HasValue ||
            this.ContextId.HasValue ||
            !string.IsNullOrEmpty(this.TryMatch) ||
            !string.IsNullOrEmpty(this.TradingAs) ||
            !string.IsNullOrEmpty(this.CompanyName) ||
            !string.IsNullOrEmpty(this.BusinessCategory) ||
            !string.IsNullOrEmpty(this.CKRegNo) ||
            !string.IsNullOrEmpty(this.VatRegNumber) ||
            !string.IsNullOrEmpty(this.RetailerId);
    }
}
public class GetRetailerProfileFilter
{
    public string RetailerId { get; set; }
    public bool? Status { get; set; }
    public int RetailerTypeId { get; set; }
}
