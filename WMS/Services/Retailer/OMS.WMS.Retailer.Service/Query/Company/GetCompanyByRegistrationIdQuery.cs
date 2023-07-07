using BuildingBlocks.Domain;
namespace OMS.WMS.Retailer.Service.Query.Company;

public record GetCompanyByRegistrationIdQuery(string RegistrationId) : IRequest<BaseApiResponse<CompanyDto>> { }