using BuildingBlocks.Domain.Enums;

namespace OMS.WMS.Company.Data.Requests.Companies;

public class GetCompanyFilter
{
    public bool? Status { get; set; }
    public CompanyContextTypeFilter CompanyContext { get; set; } = CompanyContextTypeFilter.None;
}