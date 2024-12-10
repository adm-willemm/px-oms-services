
using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;

namespace OMS.WMS.CaseManagement.Service.Models.Output;

public record CreateSalesLeadOutput
{
    public BuildingBlocks.Domain.Models.CompanyDto salesLead { get; set; } = new BuildingBlocks.Domain.Models.CompanyDto();

    public BuildingBlocks.Domain.Models.AddressDto leadAddress { get; set; } = new BuildingBlocks.Domain.Models.AddressDto();

    public BuildingBlocks.Domain.Models.PersonDto personContact { get; set; } = new BuildingBlocks.Domain.Models.PersonDto();

    public List<BuildingBlocks.Domain.Models.ContactDetailDto> contactDetails { get; set; } = new List<BuildingBlocks.Domain.Models.ContactDetailDto>();


    public CRMCaseDto crmCase { get; set; } = new CRMCaseDto();

    public JobCardDto jobCard { get; set; } = new JobCardDto();

}
