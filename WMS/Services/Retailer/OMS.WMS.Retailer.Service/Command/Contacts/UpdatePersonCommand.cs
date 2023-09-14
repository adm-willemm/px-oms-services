using OMS.WMS.Retailer.Data.Requests.Contact;

namespace OMS.WMS.Retailer.Service.Command.Contacts;

public record UpdatePersonCommand(UpdatePersonRequest UpdatePersonRequest, Guid PersonId) : IRequest<OMSResponse>;