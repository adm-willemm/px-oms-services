namespace OMS.WMS.Company.Service.Query.Contacts;

public record GetSinglePersonByIdQuery(Guid PersonId) : IRequest<OMSResponse>;