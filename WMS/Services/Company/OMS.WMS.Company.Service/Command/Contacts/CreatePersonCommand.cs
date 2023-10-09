using OMS.WMS.Company.Data.Requests.Contact;

namespace OMS.WMS.Company.Service.Command.Contacts;

public record CreatePersonCommand(CreatePersonRequest CreatePersonRequest, Guid CompanyId) : IRequest<OMSResponse>;