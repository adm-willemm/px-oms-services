using OMS.WMS.Retailer.Data.Requests.Companies;

namespace OMS.WMS.Retailer.Service.Command.Company;

public record CreateCompanyCommand(CreateCompanyRequest CreateCompanyRequest) : IRequest<OMSResponse> { }