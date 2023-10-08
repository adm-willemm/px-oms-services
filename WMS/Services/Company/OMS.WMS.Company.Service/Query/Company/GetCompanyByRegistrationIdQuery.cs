namespace OMS.WMS.Company.Service.Query.Company;

public record GetCompanyByRegistrationIdQuery(string RegistrationId) : IRequest<OMSResponse> { }