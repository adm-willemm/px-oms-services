namespace OMS.WMS.Retailer.Service.Command.Contacts;

public record DeletePersonCommand(Guid CompanyId, Guid PersonId) : IRequest<OMSResponse>;