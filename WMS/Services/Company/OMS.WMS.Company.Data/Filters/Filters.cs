
using BuildingBlocks.Domain.Enums;

namespace OMS.WMS.Company.Data.Filters;

public class GetCompaniesFilter
{
    public Guid CompanyId { get; set; } = Guid.Empty;
    public bool? IsActive { get; set; } = null;
    public string TryMatch { get; set; } = "";
    public int? ContextId { get; set; } = null;
}
public class GetRetailerProfileFilter
{
    public string RetailerId { get; set; }
    public bool? Status { get; set; }
    public int RetailerTypeId { get; set; }
}
