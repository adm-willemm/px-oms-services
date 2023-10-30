
namespace OMS.WMS.Company.Service.Core.Interfaces;
using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;

public interface ICompanyService
{
    Task<Company> GetCompanyById(Guid id);
    Task<Company> CreateCompany(Company company);
    Task<PageData<Company>> GetAllCompanies(PaginationModel Pagination, Data.Filters.GetCompaniesFilter filter, CancellationToken token = default);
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