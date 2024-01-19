
namespace OMS.WMS.Company.Service.Command.Company;

public record SaveCompanyDeltaCommand(BuildingBlocks.Domain.Models.CompanyDeltaSynchDto model) : IRequest<OMSResponse>;