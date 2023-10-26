
namespace OMS.WMS.Company.Service.Core.Interfaces;
using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;

public interface ICompanyService
{
    Task<Company> GetCompanyById(Guid id);
    Task<Company> GetCompanyByCKRegNo(string ckRegNo);
    Task<Company> GetCompanyByCompanyName(string companyName);
    Task<Company> CreateCompany(Company company); Task<PageData<Company>> GetAllCompanies(GetCompaniesFilter filter, PaginationModel pagination, CancellationToken token = default);
    Task<bool> UpdateCompany(Company company);
    Task<bool> UpdateCompanyAddress(CompanyAddress model);
    Task<bool> UpdateCompanyContact(CompanyContactPerson model);
    Task<CompanyAddress> CreateCompanyAddress(CompanyAddress model);
    Task<CompanyAddress> GetCompanyAddress(Guid companyId, Guid addressId, int addressTypeId);
    Task<IEnumerable<CompanyAddress>> GetCompanyAddresses(Guid companyId);
    Task<CompanyContactPerson> CreateCompanyContactPerson(CompanyContactPerson model);
    Task<CompanyContactPerson> GetCompanyContactPerson(Guid companyId, Guid personId, int contactTypeId);
    Task<IEnumerable<CompanyContactPerson>> GetAllCompanyContacts(Guid companyId);
    Task<IEnumerable<CompanyType>> GetCompanyTypes();
}