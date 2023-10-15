using BuildingBlocks.Domain.Enums;
using Mapster;
using Microsoft.EntityFrameworkCore;
using OMS.WMS.Data;
using OMS.WMS.Company.Data;
using OMS.WMS.Company.Data.Requests.Companies;
using System.Drawing.Printing;

namespace OMS.WMS.Company.Service.Core.Implementation;
using BuildingBlocks.Domain.Entities;

public class CompanyService : ICompanyService
{
    private readonly IRepositoryService<Company> _repository;
    private readonly IRepositoryService<CompanyAddress> _companyAddressRepository;
    private readonly IRepositoryService<CompanyContactPerson> _companyContactRepository;
    private readonly IRepositoryService<CompanyType> _companyTypeRepository;
    private readonly OMSWMSDbContext _context;
    public CompanyService(IRepositoryService<Company> repository, IRepositoryService<CompanyAddress> companyAddressRepository,
                           IRepositoryService<CompanyContactPerson> companyContactRepository, OMSWMSDbContext oMSWMSDbContext,
                           IRepositoryService<CompanyType> companyTypeRepository)
    {
        _repository = repository;
        _companyAddressRepository = companyAddressRepository;
        _companyContactRepository = companyContactRepository;
        _context = oMSWMSDbContext;
        _companyTypeRepository = companyTypeRepository;
    }

    public async Task<Company> CreateCompany(CreateCompanyRequest createCompanyRequest)
    => await _repository.InsertAsync(createCompanyRequest.ToCompanyDto());

    public async Task<CompanyAddress> CreateCompanyAddress(CreateCompanyAddressRequest createCompanyAddressRequest, Guid companyId)
    => await _companyAddressRepository.InsertAsync(createCompanyAddressRequest.ToCompanyAddressDto(companyId).Adapt<CompanyAddress>());

    public async Task<Company> CreateCompanyBranch(CreateCompanyBranchRequest createCompanyBranchRequest, Guid companyId)
    => await _repository.InsertAsync(createCompanyBranchRequest.ToCompanyDto(companyId));

    public async Task<CompanyContactPerson> CreateCompanyContactPerson(CreateCompanyContactPersonRequest companyContactPersonRequest, Guid companyId)
    => await _companyContactRepository.InsertAsync(companyContactPersonRequest.ToCompanyContactPersonDto(companyId));

    public async Task<bool> UpdateCompany(Company company)
    => await _repository.UpdateAsync(company);

    public async Task<bool> UpdateCompanyAddress(CompanyAddress companyAddress)
    => await _companyAddressRepository.UpdateAsync(companyAddress);

    public async Task<List<Company>> GetAllCompanies(GetCompanyFilter filter)
    {
        var response = _context.Companies.AsQueryable();

        if (filter.CompanyContext == CompanyTypeEnum.All)
            response = response.Include(e => e.Courier).Include(e => e.RetailerProfile).Include(e => e.Supplier);

        if (filter.CompanyContext == CompanyTypeEnum.Courier)
            response = response.Where(x => x.Courier != null).Include(e => e.Courier);

        if (filter.CompanyContext == CompanyTypeEnum.Retailer)
            response = response.Where(x => x.RetailerProfile != null).Include(e => e.RetailerProfile);

        if (filter.CompanyContext == CompanyTypeEnum.Supplier)
            response = response.Where(x => x.Supplier != null).Include(e => e.Supplier);

        response = response.Where(e => e.IsActive == filter.Status);

        return await response.ToListAsync();
    }

    public async Task<Tuple<List<Company>, int>> GetAllCompanies(int page, int pageSize, GetCompanyFilter filter)
    {
        var response = _context.Companies.AsQueryable();

        if (filter.CompanyContext == CompanyTypeEnum.All)
            response = response.Include(e => e.Courier).Include(e => e.RetailerProfile).Include(e => e.Supplier);

        if (filter.CompanyContext == CompanyTypeEnum.Courier)
            response = response.Where(x => x.Courier != null).Include(e => e.Courier);

        if (filter.CompanyContext == CompanyTypeEnum.Retailer)
            response = response.Where(x => x.RetailerProfile != null).Include(e => e.RetailerProfile);

        if (filter.CompanyContext == CompanyTypeEnum.Supplier)
            response = response.Where(x => x.Supplier != null).Include(e => e.Supplier);

        if (filter.CompanyContext == CompanyTypeEnum.None)
            response = response.Where(x => x.RetailerProfile == null).Include(e => e.Supplier).Include(e => e.Courier);

        if (filter.Status.HasValue)
        {
            response = response.Where(e => e.IsActive == filter.Status);
        }

        var itemCount = await response.CountAsync();
        var result = await response.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

        return Tuple.Create(result, itemCount);
    }

    public async Task<IEnumerable<CompanyType>> GetCompanyTypes()
    => await _companyTypeRepository.GetAllAsync(x => x.IsActive);

    public async Task<CompanyAddress> GetCompanyAddress(Guid companyId, Guid addressId, int addressTypeId)
    => await _companyAddressRepository.GetAsync(x => x.CompanyId == companyId && x.AddressId == addressId && x.AddressTypeId == addressTypeId);

    public async Task<IEnumerable<CompanyAddress>> GetCompanyAddressesByCompanyId(Guid companyId)
    => await _companyAddressRepository.GetAllAsync(x => x.CompanyId == companyId);

    public async Task<Company> GetCompanyById(Guid id)
    {
        var query = _context.Set<Company>().AsQueryable();

        query = query
            .Where(x => x.Id == id)
            .Include(c => c.Courier)
            .Include(r => r.RetailerProfile)
            .Include(s => s.Supplier);
           
        var model = await query.FirstOrDefaultAsync();
        return model;
    }
    
    public async Task<Company> GetCompanyByRegistrationId(string regId)
    => await _repository.GetAsync(x => x.CKRegNo == regId);

    public async Task<Company> GetCompanyByCompanyName(string companyName)
    => await _repository.GetAsync(x => x.TradingAs == companyName);

    public async Task<CompanyContactPerson> GetCompanyContactPerson(Guid companyId, Guid personId, int contactTypeId)
    => await _companyContactRepository.GetAsync(x => x.CompanyId == companyId && x.PersonId == personId && x.ContactTypeId == contactTypeId);

    public async Task<bool> UpdateCompanyContact(CompanyContactPerson companyContactPerson)
    => await _companyContactRepository.UpdateAsync(companyContactPerson);

    public async Task<IEnumerable<CompanyContactPerson>> GetAllCompanyContacts(Guid companyId)
    {
        return await _companyContactRepository.GetAllAsync(x => x.CompanyId == companyId);
    }
}