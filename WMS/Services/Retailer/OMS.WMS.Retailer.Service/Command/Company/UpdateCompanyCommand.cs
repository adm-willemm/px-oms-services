using OMS.WMS.Retailer.Data.Requests.Companies;

namespace OMS.WMS.Retailer.Service.Command.Company;

public record UpdateCompanyCommand(UpdateCompanyRequest UpdateCompanyRequest, Guid CompanyId) : IRequest<OMSResponse>;