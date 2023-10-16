using OMS.WMS.Company.Data.Requests.Companies;

namespace OMS.WMS.Company.Service.Command.Company;

public record UpdateCompanyContactPersonCommand(UpdateCompanyContactPersonRequest UpdateCompanyContactPersonRequest) : IRequest<OMSResponse> { }