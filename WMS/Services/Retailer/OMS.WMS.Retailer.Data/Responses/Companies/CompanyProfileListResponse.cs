using BuildingBlocks.Domain.Models.Response;

namespace OMS.WMS.Retailer.Data.Responses.Companies;

public record CompanyProfileListResponse : PageDetails
{
    public List<CompanyProfileResponse> CompanyProfileResponse {  get; set; }
}