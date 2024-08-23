namespace OMS.WMS.Company.Service.Query.Company;

public record GetPersonCompanysByPersonIdQuery(Guid personId) : IRequest<OMSResponse> { }