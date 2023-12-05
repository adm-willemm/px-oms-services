namespace OMS.WMS.Company.Service.Command.Contacts;

public record DeleteAddressCommand(Guid AddressId) : IRequest<OMSResponse>;