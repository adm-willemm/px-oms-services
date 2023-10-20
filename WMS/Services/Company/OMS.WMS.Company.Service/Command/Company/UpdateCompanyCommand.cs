using OMS.WMS.Company.Data.Requests.Companies;

namespace OMS.WMS.Company.Service.Command.Company;

public record UpdateCompanyCommand(Data.Requests.Companies.Company UpdateCompanyRequest) : IRequest<OMSResponse>;