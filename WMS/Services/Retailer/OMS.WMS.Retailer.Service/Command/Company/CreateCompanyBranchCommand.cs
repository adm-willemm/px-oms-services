using OMS.WMS.Retailer.Data.Requests.Companies;

namespace OMS.WMS.Retailer.Service.Command.Company;

public record CreateCompanyBranchCommand(CreateCompanyBranchRequest CreateCompanyBranchRequest, Guid CompanyId) : IRequest<OMSResponse>;