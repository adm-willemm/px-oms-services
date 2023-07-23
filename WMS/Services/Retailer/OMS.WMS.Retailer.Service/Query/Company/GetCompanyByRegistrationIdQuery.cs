namespace OMS.WMS.Retailer.Service.Query.Company;

public record GetCompanyByRegistrationIdQuery(string RegistrationId) : IRequest<OMSResponse> { }