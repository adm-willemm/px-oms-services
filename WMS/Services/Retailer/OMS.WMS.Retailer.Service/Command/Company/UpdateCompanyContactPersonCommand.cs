using OMS.WMS.Retailer.Data.Requests.Companies;

namespace OMS.WMS.Retailer.Service.Command.Company;

public record UpdateCompanyContactPersonCommand(UpdateCompanyContactPersonRequest UpdateCompanyContactPersonRequest, Guid CompanyId) : IRequest<OMSResponse> { }