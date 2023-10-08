using OMS.WMS.Company.Data.Requests.Companies;

namespace OMS.WMS.Company.Service.Command.Company;

public record UpdateCompanyBranchCommand(UpdateCompanyBranchRequest UpdateCompanyBranchRequest, Guid CompanyId) : IRequest<OMSResponse>;