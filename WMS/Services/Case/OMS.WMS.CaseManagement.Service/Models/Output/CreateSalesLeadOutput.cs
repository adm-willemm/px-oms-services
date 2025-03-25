
using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;

namespace OMS.WMS.CaseManagement.Service.Models.Output;

public record CreateSalesLeadOutput
{
    public BuildingBlocks.Domain.Models.CompanyDto salesLead { get; set; } = new BuildingBlocks.Domain.Models.CompanyDto();

    public BuildingBlocks.Domain.Entities.Address leadAddress { get; set; } = new BuildingBlocks.Domain.Entities.Address();

    public BuildingBlocks.Domain.Models.PersonDto personContact { get; set; } = new BuildingBlocks.Domain.Models.PersonDto();

    public List<BuildingBlocks.Domain.Models.ContactDetailDto> contactDetails { get; set; } = new List<BuildingBlocks.Domain.Models.ContactDetailDto>();


    public CRMCase crmCase { get; set; } = new CRMCase();

    public JobCard jobCard { get; set; } = new JobCard();

}
