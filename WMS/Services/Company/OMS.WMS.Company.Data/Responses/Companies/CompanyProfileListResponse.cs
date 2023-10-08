using BuildingBlocks.Domain.Models.Response;

namespace OMS.WMS.Company.Data.Responses.Companies;

public record CompanyProfileListResponse : PageDetails
{
    public List<CompanyProfileResponse> CompanyProfileResponse {  get; set; }
}