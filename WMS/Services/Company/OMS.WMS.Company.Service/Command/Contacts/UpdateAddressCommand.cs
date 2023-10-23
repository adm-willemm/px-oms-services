
namespace OMS.WMS.Company.Service.Command.Contacts;

public record UpdateAddressCommand(BuildingBlocks.Domain.Models.AddressDto model) : IRequest<OMSResponse>;