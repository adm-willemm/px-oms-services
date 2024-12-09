
using BuildingBlocks.Domain.Entities;

namespace OMS.WMS.CaseManagement.Service.Models.Input;

public record CreateSalesLeadInput
{
    public BuildingBlocks.Domain.Models.CompanyDto salesLead { get; set; } = new BuildingBlocks.Domain.Models.CompanyDto();

    public CreateCaseInputModel crmCase { get; set; } = new CreateCaseInputModel();

    public CreateJobCardInputModel jobCard { get; set; } = new CreateJobCardInputModel();

}
