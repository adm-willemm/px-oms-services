using OMS.WMS.Company.Data.Requests.Companies;

namespace OMS.WMS.Company.Service.Core.Interfaces;
using BuildingBlocks.Domain.Entities;

public interface ICompanyService
{
    Task<Company> GetCompanyById(Guid id);
    Task<Company> GetCompanyByCKRegNo(string regId);
    Task<Company> GetCompanyByCompanyName(string companyName);
    Task<Company> CreateCompany(Company company);
    Task<Tuple<List<Company>, int>> GetAllCompanies(int page, int pageSize, GetCompanyFilter filter);
    Task<bool> UpdateCompany(Company company);
    Task<bool> UpdateCompanyAddress(CompanyAddress model);
    Task<bool> UpdateCompanyContact(CompanyContactPerson model);
    Task<CompanyAddress> CreateCompanyAddress(CompanyAddress model);
    Task<CompanyAddress> GetCompanyAddress(Guid companyId, Guid addressId, int addressTypeId);
    Task<IEnumerable<CompanyAddress>> GetCompanyAddressesByCompanyId(Guid companyId);
    Task<CompanyContactPerson> CreateCompanyContactPerson(CompanyContactPerson model);
    Task<CompanyContactPerson> GetCompanyContactPerson(Guid companyId, Guid personId, int contactTypeId);
    Task<IEnumerable<CompanyContactPerson>> GetAllCompanyContacts(Guid companyId);
    Task<IEnumerable<CompanyType>> GetCompanyTypes();
}