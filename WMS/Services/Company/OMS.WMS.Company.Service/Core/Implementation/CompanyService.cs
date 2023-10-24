using Microsoft.EntityFrameworkCore;
using OMS.WMS.Data;

namespace OMS.WMS.Company.Service.Core.Implementation;

using BuildingBlocks.Infrastructure.Extensions;
using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using System.Linq.Expressions;
using MongoDB.Driver.Core.Operations;
using System.Threading;
using System.Collections.Generic;

public class CompanyService : ICompanyService
{
    private readonly OMSWMSDbContext _context;

    private readonly IRepositoryService<Company> _repositoryService;
    private readonly IRepositoryService<CompanyAddress> _companyAddressesService;
    private readonly IRepositoryService<CompanyType> _companyTypeService;
    private readonly IRepositoryService<CompanyContactPerson> _companyContactPersonsService;

    public CompanyService(
            IRepositoryService<Company> repositoryService,
            IRepositoryService<CompanyAddress> companyAddressesService,
            IRepositoryService<CompanyType> companyTypeService,
            IRepositoryService<CompanyContactPerson> companyContactPersonsService)
    {
        _repositoryService = repositoryService;
        _companyAddressesService = companyAddressesService;
        _companyTypeService = companyTypeService;
        _companyContactPersonsService = companyContactPersonsService;
    }

    public async Task<Company> CreateCompany(Company model)
    {
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        await _context.Companies.AddAsync(model);
        if (await _context.SaveChangesAsync() == 1)
            return model;

        return null;
    }
    public async Task<CompanyAddress> CreateCompanyAddress(CompanyAddress model)
    {
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        await _context.CompanyAddresses.AddAsync(model);
        if (await _context.SaveChangesAsync() == 1)
            return model;

        return null;
    }
    public async Task<CompanyContactPerson> CreateCompanyContactPerson(CompanyContactPerson model)
    {
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        await _context.CompanyContactPeople.AddAsync(model);
        await _context.SaveChangesAsync();

        return model;
    }

    public async Task<bool> UpdateCompany(Company model)
    {
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        _context.Companies.Update(model);

        return await _context.SaveChangesAsync() > 0;
    }
    public async Task<bool> UpdateCompanyAddress(CompanyAddress model)
    {
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        _context.CompanyAddresses.Update(model);

        return await _context.SaveChangesAsync() > 0;
    }
    public async Task<bool> UpdateCompanyContact(CompanyContactPerson model)
    {
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        _context.CompanyContactPeople.Update(model);

        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<PageData<Company>> GetAllCompanies(PaginationModel pagination, GetCompaniesFilter filter)
    {
        Expression<Func<Company, bool>> query_filter = null;
        if (filter.IsActive.HasValue)
        {
            //  todo:   add other filters here!
            query_filter = e => (!filter.IsActive.HasValue || (e.IsActive.HasValue && e.IsActive.Value == filter.IsActive.Value));
        }

        return await _repositoryService.GetAsync(pagination, query_filter, query => query.ExtendCompanyIncludes());
    }
    public async Task<Company> GetCompanyById(Guid id)
        => await _repositoryService.GetByKeyAsync(filter: e => e.Id == id, includeFunc: query => query.ExtendCompanyIncludes());
    public async Task<Company> GetCompanyByCKRegNo(string ckRegNo)  
        => await _repositoryService.GetByKeyAsync(filter: e => e.CKRegNo == ckRegNo);
    public async Task<Company> GetCompanyByCompanyName(string companyName)
        => await _repositoryService.GetByKeyAsync(filter: e => e.TradingAs == companyName);
    public async Task<IEnumerable<CompanyType>> GetCompanyTypes()
        => await _companyTypeService.GetAsync(filter: e => e.IsActive);
    public async Task<CompanyAddress> GetCompanyAddress(Guid companyId, Guid addressId, int addressTypeId)
        => await _companyAddressesService.GetSingleAsync(
                            includeFunc: query => query.Include(e => e.AddressType).Include(e => e.Address),
                            filter: e => e.CompanyId == companyId && e.AddressId == addressId && e.AddressTypeId == addressTypeId);
    public async Task<IEnumerable<CompanyAddress>> GetCompanyAddresses(Guid companyId)
        => await _companyAddressesService.GetAsync(
                            includeFunc: query => query.Include(e => e.AddressType).Include(e => e.Address),
                            filter: e => e.CompanyId == companyId);
    public async Task<CompanyContactPerson> GetCompanyContactPerson(Guid companyId, Guid personId, int contactTypeId)
        => await _companyContactPersonsService.GetSingleAsync(filter: e => e.CompanyId == companyId && e.PersonId == personId && e.ContactTypeId == contactTypeId);
    public async Task<IEnumerable<CompanyContactPerson>> GetAllCompanyContacts(Guid companyId)
        => await _companyContactPersonsService.GetAsync(filter: e => e.CompanyId == companyId);
}