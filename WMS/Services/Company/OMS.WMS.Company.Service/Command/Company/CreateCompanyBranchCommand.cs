
namespace OMS.WMS.Company.Service.Command.Company;

public record CreateCompanyBranchCommand(BuildingBlocks.Domain.Models.CompanyDto model) : IRequest<OMSResponse>;