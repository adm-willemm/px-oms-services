using OMS.WMS.Retailer.Data.Requests.Companies;
using OMS.WMS.Retailer.Data.Responses.Companies;

namespace OMS.WMS.Retailer.Service.Command.Company;

public record CreateCompanyCommand(CreateCompanyRequest CreateCompanyRequest) : IRequest<BaseApiResponse<CreateCompanyResponse>> { }