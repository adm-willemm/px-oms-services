using OMS.WMS.Company.Data.Requests.Companies;

namespace OMS.WMS.Company.Service.Command.Company;

public record CreateCompanyBranchCommand(CreateCompanyBranchRequest CreateCompanyBranchRequest, Guid CompanyId) : IRequest<OMSResponse>;