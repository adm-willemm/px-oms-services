namespace OMS.WMS.Company.Service.Query.Company;

public record GetCompanyByIdQuery(Guid Id) : IRequest<OMSResponse> { }