
namespace OMS.WMS.Company.Data.Responses.Companies;

using BuildingBlocks.Domain.Models.Response;

public record CompanyProfileListResponse : PageDetails
{
    public List<CompanyDto> Companies {  get; set; }
}