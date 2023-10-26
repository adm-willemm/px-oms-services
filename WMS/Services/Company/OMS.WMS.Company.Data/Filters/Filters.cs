
using BuildingBlocks.Domain.Enums;

namespace OMS.WMS.Company.Data.Filters;

public class GetCompaniesFilter
{
    public Guid CompanyId { get; set; } = Guid.Empty;
    public bool? IsActive { get; set; } = null;
    public string BusinessCategory { get; set; } = "";
    public string TradingAs { get; set; } = "";
    public string CompanyName { get; set; } = "";
    public string CKRegNo { get; set; } = "";
    public string VatRegNo { get; set; } = "";
    public string RetailerId { get; set; } = "";
    public CompanyContextIdFilter? CompanyContextId { get; set; } = null;
}
public class GetRetailerProfileFilter
{
    public string RetailerId { get; set; }
    public bool? Status { get; set; }
    public int RetailerTypeId { get; set; }
}
