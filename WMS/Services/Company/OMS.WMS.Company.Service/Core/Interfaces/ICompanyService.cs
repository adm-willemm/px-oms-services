using OMS.WMS.Company.Data.Requests.Companies;

namespace OMS.WMS.Company.Service.Core.Interfaces;
using BuildingBlocks.Domain.Entities;

public interface ICompanyService
{
    Task<Company> GetCompanyById(Guid id);
    Task<Company> GetCompanyByRegistrationId(string regId);
    Task<Company> GetCompanyByCompanyName(string companyName);
    Task<Company> CreateCompany(CreateCompanyRequest createCompanyRequest);
    Task<Company> CreateCompanyBranch(CreateCompanyBranchRequest createCompanyBranchRequest, Guid companyId);
    Task<Tuple<List<Company>, int>> GetAllCompanies(int page, int pageSize, GetCompanyFilter filter);
    Task<List<Company>> GetAllCompanies(GetCompanyFilter filter);
    Task<bool> UpdateCompany(Company company);
    Task<bool> UpdateCompanyAddress(CompanyAddress companyAddress);
    Task<bool> UpdateCompanyContact(CompanyContactPerson companyContactPerson);
    Task<CompanyAddress> CreateCompanyAddress(CreateCompanyAddressRequest createCompanyAddressRequest, Guid companyId);
    Task<CompanyAddress> GetCompanyAddress(Guid companyId, Guid addressId, int addressTypeId);
    Task<IEnumerable<CompanyAddress>> GetCompanyAddressesByCompanyId(Guid companyId);
    Task<CompanyContactPerson> CreateCompanyContactPerson(CreateCompanyContactPersonRequest companyContactPersonRequest, Guid companyId);
    Task<CompanyContactPerson> GetCompanyContactPerson(Guid companyId, Guid personId, int contactTypeId);
    Task<IEnumerable<CompanyContactPerson>> GetAllCompanyContacts(Guid companyId);
    Task<IEnumerable<CompanyType>> GetCompanyTypes();
}