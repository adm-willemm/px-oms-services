using OMS.WMS.Company.Data.Requests.Companies;

namespace OMS.WMS.Company.Service.Command.Company;

public record UpdateCompanyAddressCommand(UpdateCompanyAddressRequest UpdateCompanyAddressRequest, Guid CompanyId) : IRequest<OMSResponse> { }