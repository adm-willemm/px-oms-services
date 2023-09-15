using OMS.WMS.Retailer.Data.Requests.Contact;

namespace OMS.WMS.Retailer.Service.Command.Contacts;

public record UpdateAddressCommand(UpdateAddressRequest UpdateAddressRequest, Guid AddressId) : IRequest<OMSResponse>;