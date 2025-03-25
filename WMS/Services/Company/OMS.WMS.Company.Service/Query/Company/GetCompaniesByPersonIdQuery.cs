namespace OMS.WMS.Company.Service.Query.Company;

public record GetCompaniesByPersonIdQuery(Guid personId) : IRequest<OMSResponse> { }