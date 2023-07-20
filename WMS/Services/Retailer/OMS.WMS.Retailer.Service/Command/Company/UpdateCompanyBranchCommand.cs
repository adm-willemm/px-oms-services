using OMS.WMS.Retailer.Data.Requests.Companies;

namespace OMS.WMS.Retailer.Service.Command.Company;

public record UpdateCompanyBranchCommand(UpdateCompanyBranchRequest UpdateCompanyBranchRequest, Guid CompanyId) : IRequest<OMSResponse>;