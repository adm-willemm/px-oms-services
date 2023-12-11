
namespace OMS.WMS.Company.Service.Command.Company;

public record UpdateCompanyAddressCommand(BuildingBlocks.Domain.Models.AddressDto model) : IRequest<OMSResponse> { }