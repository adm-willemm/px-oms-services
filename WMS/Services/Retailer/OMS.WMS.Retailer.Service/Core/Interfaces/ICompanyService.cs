using OMS.WMS.Retailer.Data.Requests.Companies;

namespace OMS.WMS.Retailer.Service.Core.Interfaces;

public interface ICompanyService
{
    Task<Company> GetCompanyById(Guid id);
    Task<Company> GetCompanyByRegistrationId(string regId);
    Task<Company> CreateCompany(CreateCompanyRequest createCompanyRequest);
    Task<IEnumerable<Company>> GetAllCompanies();
    Task<bool> DisableCompany(Company company);
}