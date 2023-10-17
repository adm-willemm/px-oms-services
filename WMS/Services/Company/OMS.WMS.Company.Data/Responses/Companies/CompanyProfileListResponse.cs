using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;

namespace OMS.WMS.Company.Data.Responses.Companies;

public record CompanyProfileListResponse : PageDetails
{
    public List<CompanyDto> Companies {  get; set; }
}