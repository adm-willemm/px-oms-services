using OMS.WMS.Company.Data.Requests.Contact;

namespace OMS.WMS.Company.Service.Command.Contacts;

public record UpdateAddressCommand(UpdateAddressRequest UpdateAddressRequest, Guid AddressId) : IRequest<OMSResponse>;