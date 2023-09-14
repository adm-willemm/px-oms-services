using BuildingBlocks.Domain.Enums;

namespace OMS.WMS.Retailer.Data.Requests.Companies;

public class GetCompanyFilter
{
    public int CompanyType { get; set; }
    public string CompanyName { get; set; }
    public bool Status { get; set; } = true;
    public GetCompanyTypeFilterEnum GetCompanyTypeFilter { get; set; } = GetCompanyTypeFilterEnum.None;
}