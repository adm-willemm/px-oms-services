
namespace OMS.WMS.Company.Service.Command.Company;

public record CreateCompanyAddressCommand(BuildingBlocks.Domain.Models.AddressDto model) : IRequest<OMSResponse>;