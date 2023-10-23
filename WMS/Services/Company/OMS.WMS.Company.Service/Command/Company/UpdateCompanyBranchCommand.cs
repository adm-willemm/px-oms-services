
namespace OMS.WMS.Company.Service.Command.Company;

public record UpdateCompanyBranchCommand(BuildingBlocks.Domain.Models.CompanyDto model) : IRequest<OMSResponse>;