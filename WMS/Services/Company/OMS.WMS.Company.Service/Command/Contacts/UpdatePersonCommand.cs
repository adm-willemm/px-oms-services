using OMS.WMS.Company.Data.Requests.Contact;

namespace OMS.WMS.Company.Service.Command.Contacts;

public record UpdatePersonCommand(UpdatePersonRequest UpdatePersonRequest, Guid PersonId) : IRequest<OMSResponse>;