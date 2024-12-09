
using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;

namespace OMS.WMS.CaseManagement.Service.Models.Output;

public record CreateSalesLeadOutput
{
    public BuildingBlocks.Domain.Models.CompanyDto salesLead { get; set; } = new BuildingBlocks.Domain.Models.CompanyDto();

    public CRMCaseDto crmCase { get; set; } = new CRMCaseDto();

    public JobCardDto jobCard { get; set; } = new JobCardDto();

}
