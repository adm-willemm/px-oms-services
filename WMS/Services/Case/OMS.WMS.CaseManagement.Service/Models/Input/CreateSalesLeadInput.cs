
using BuildingBlocks.Domain.Entities;

namespace OMS.WMS.CaseManagement.Service.Models.Input;

public record CreateSalesLeadInput
{
    public BuildingBlocks.Domain.Models.CompanyDto salesLead { get; set; } = new BuildingBlocks.Domain.Models.CompanyDto();

    public BuildingBlocks.Domain.Models.AddressDto leadAddress { get; set; } = new BuildingBlocks.Domain.Models.AddressDto();

    public BuildingBlocks.Domain.Models.PersonDto personContact { get; set; } = new BuildingBlocks.Domain.Models.PersonDto();

    public List<BuildingBlocks.Domain.Models.ContactDetailDto> contactDetails { get; set; } = new List<BuildingBlocks.Domain.Models.ContactDetailDto>();

    public CreateCaseInputModel crmCase { get; set; } = new CreateCaseInputModel();

    public CreateJobCardInputModel jobCard { get; set; } = new CreateJobCardInputModel();

}
