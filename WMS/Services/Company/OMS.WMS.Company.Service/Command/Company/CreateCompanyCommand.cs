
namespace OMS.WMS.Company.Service.Command.Company;

public record CreateCompanyCommand(BuildingBlocks.Domain.Models.CompanyDto model) : IRequest<OMSResponse> { }