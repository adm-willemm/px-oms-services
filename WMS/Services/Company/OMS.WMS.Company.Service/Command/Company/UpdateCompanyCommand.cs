
namespace OMS.WMS.Company.Service.Command.Company;

public record UpdateCompanyCommand(BuildingBlocks.Domain.Models.CompanyDto model) : IRequest<OMSResponse>;