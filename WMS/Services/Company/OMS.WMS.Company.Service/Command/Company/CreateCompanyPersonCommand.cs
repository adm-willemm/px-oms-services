
namespace OMS.WMS.Company.Service.Command.Company;

public record CreateCompanyPersonCommand(BuildingBlocks.Domain.Models.CompanyPersonDto model) : IRequest<OMSResponse>;