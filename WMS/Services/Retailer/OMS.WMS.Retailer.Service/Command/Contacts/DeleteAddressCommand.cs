namespace OMS.WMS.Retailer.Service.Command.Contacts;

public record DeleteAddressCommand(Guid AddressId) : IRequest<OMSResponse>;