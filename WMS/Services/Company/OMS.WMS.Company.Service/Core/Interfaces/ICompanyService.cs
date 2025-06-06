
namespace OMS.WMS.Company.Service.Core.Interfaces;
using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using OMS.WMS.Company.Data.Filters;
using OMS.WMS.Company.Data.Responses.Retailers;

public interface ICompanyService
{
    Task<Company> GetCompanyById(Guid id);
    Task<Company> CreateCompany(Company company);

    Task<bool> CreateCompanyPerson(Guid companyId, Guid personId);
    Task<PageData<Company>> GetAllCompanies(PaginationModel Pagination, Data.Filters.GetCompaniesFilter filter, CancellationToken token = default);
    Task<bool> UpdateCompany(Company company);
    Task<bool> UpdateCompanyAddress(Address model);
    //Task<bool> UpdateCompanyContact(CompanyContactPerson model);
    Task<Address> CreateCompanyAddress(Address model);
    Task<Address> GetCompanyAddress(Guid companyId);
    Task<IEnumerable<Address>> GetCompanyAddresses(Guid companyId);
    //Task<IEnumerable<CompanyAddress>> GetCompanyAddresses(Guid companyId);
    //Task<CompanyContactPerson> CreateCompanyContactPerson(CompanyContactPerson model);
    //Task<CompanyContactPerson> GetCompanyContactPerson(Guid companyId, Guid personId, int contactTypeId);
    //Task<IEnumerable<CompanyContactPerson>> GetAllCompanyContacts(Guid companyId);
    Task<IEnumerable<CompanyType>> GetCompanyTypes();
    Task<IEnumerable<BusinessCategory>> GetBusinessCategories();
    Task<IEnumerable<SequenceNumber>> GetSequenceNumbers();
    Task<IEnumerable<CompanyStatus>> GetCompanyStatuses();

    Task<Bank> GetBankById(int id);
    Task<PageData<Bank>> GetAllBanks(PaginationModel Pagination, Data.Filters.GetBanksFilter filter, CancellationToken token = default);
    Task<bool> UpdateCompanyBankDetail(CompanyBankDetail model);

    Task<CompanyBankDetail> CreateCompanyBankDetail(CompanyBankDetail model);
    Task<CompanyBankDetail> GetCompanyBankDetails(Guid companyId, int bankId, int bankAccountTypeId, int bankBranchId);

    Task<IEnumerable<BankBranch>> GetBankBranchesByBankId(int bankId);

    Task<PageData<CompanyBankDetail>> GetAllCompanyBanksDetails(PaginationModel Pagination, Data.Filters.GetCompanyBankDetailsFilter filter, CancellationToken token = default);

    Task<IEnumerable<CompanyBankDetail>> GetAllCompanyBankDetailsByCompanyId(Guid companyId);

    Task<BankAccountType> GetBankAccountTypeById(int id);

    Task<BankBranch> GetBankBranchById(int id);

    Task<CompanyBankDetail> GetCompanyBankDetailById(Guid id);

    Task<IEnumerable<BankAccountType>> GetAllBankAccountTypes();

    Task<IEnumerable<Bank>> GetAllActiveBanks();

    Task<PageData<CompanyDocument>> GetAllCompanyDocuments(PaginationModel pagination, GetCompanyDocumentsFilter filter, CancellationToken token = default);

    Task<IEnumerable<Company>> GetCompaniesByPersonId(Guid personId);

    Task<IEnumerable<WHTClassTypeResponse>> GetAllWHTClassWHTType(CancellationToken token = default);

    Task<CompanyAudit> GetCompanyAuditByIdAndVersionId(Guid id, int versionId);

    Task<IEnumerable<Company>> GetPersonCompanysByPersonId(Guid personId);

    Task<IEnumerable<Company>> GetAllSuppliers();
}