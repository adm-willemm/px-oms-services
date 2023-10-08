using OMS.WMS.Company.Data.Requests.Companies;

namespace OMS.WMS.Company.Service.Command.Company;

public record CreateCompanyAddressCommand(CreateCompanyAddressRequest CreateCompanyAddressRequest, Guid CompanyId) : IRequest<OMSResponse>;