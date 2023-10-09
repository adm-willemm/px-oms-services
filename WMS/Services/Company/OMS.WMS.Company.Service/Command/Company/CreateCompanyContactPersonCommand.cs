using OMS.WMS.Company.Data.Requests.Companies;

namespace OMS.WMS.Company.Service.Command.Company;

public record CreateCompanyContactPersonCommand(CreateCompanyContactPersonRequest CreateCompanyContactPersonRequest, Guid CompanyId) : IRequest<OMSResponse>;