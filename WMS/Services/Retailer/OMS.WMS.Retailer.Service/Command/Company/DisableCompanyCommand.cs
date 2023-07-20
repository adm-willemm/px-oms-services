using OMS.WMS.Retailer.Data.Requests.Companies;

namespace OMS.WMS.Retailer.Service.Command.Company;

public record DisableCompanyCommand(DisableCompanyRequest DisableCompanyRequest, Guid CompanyId) : IRequest<BaseApiResponse<bool>>;
