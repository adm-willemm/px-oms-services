using OMS.WMS.Retailer.Data.Requests.Companies;

namespace OMS.WMS.Retailer.Service.Command.Company;

public record CreateCompanyContactPersonCommand(CreateCompanyContactPersonRequest CreateCompanyContactPersonRequest, Guid CompanyId) : IRequest<OMSResponse>;