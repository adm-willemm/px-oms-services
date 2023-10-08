using OMS.WMS.Company.Data.Requests.Companies;

namespace OMS.WMS.Company.Service.Command.Company;

public record DisableCompanyCommand(DisableCompanyRequest DisableCompanyRequest, Guid CompanyId) : IRequest<OMSResponse>;
