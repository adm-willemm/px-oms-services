using BuildingBlocks.Domain;

namespace OMS.WMS.Retailer.Service.Query.Company;

public class GetAllCompaniesQuery : IRequest<BaseApiResponse<IEnumerable<CompanyDto>>> { }