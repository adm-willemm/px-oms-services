using OMS.WMS.Retailer.Data.Requests.Companies;

namespace OMS.WMS.Retailer.Service.Command.Company;

public record UpdateCompanyAddressCommand(UpdateCompanyAddressRequest UpdateCompanyAddressRequest, Guid CompanyId) : IRequest<OMSResponse> { }