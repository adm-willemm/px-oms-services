namespace OMS.WMS.Company.Service.Command.Contacts;

public record DeletePersonCommand(Guid CompanyId, Guid PersonId) : IRequest<OMSResponse>;