using BuildingBlocks.Domain.Enums;

namespace OMS.WMS.Retailer.Data.Requests.Companies;

public class GetCompanyFilter
{
    public bool Status { get; set; } = true;
    public CompanyTypeEnum CompanyContext { get; set; } = CompanyTypeEnum.None;
}