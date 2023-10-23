
namespace OMS.WMS.Company.Service.Command.Address;

public record CreateAddressCommand(BuildingBlocks.Domain.Models.AddressDto model) : IRequest<OMSResponse>;