using OMS.WMS.Company.Data.Requests.Companies;

namespace OMS.WMS.Company.Service.Command.Company;

public record UpdateCompanyCommand(UpdateCompanyRequest UpdateCompanyRequest, Guid CompanyId) : IRequest<OMSResponse>;