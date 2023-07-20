using OMS.WMS.Retailer.Data.Requests.Companies;

namespace OMS.WMS.Retailer.Service.Command.Company;

public record CreateCompanyAddressCommand(CreateCompanyAddressRequest CreateCompanyAddressRequest, Guid CompanyId) : IRequest<OMSResponse>;