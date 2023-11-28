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
using OMS.WMS.Company.Data.Filters;
using BuildingBlocks.Infrastructure.ExtensionsManager;

public class CompanyService : ICompanyService
{
    private readonly OMSWMSDbContext _context;

    private readonly IRepositoryService<Company> _repositoryService;
    private readonly IRepositoryService<CompanyAddress> _companyAddressesService;
    private readonly IRepositoryService<CompanyType> _companyTypeService;
    private readonly IRepositoryService<CompanyContactPerson> _companyContactPersonsService;

    public CompanyService(
        OMSWMSDbContext context,
            IRepositoryService<Company> repositoryService,
            IRepositoryService<CompanyAddress> companyAddressesService,
            IRepositoryService<CompanyType> companyTypeService,
            IRepositoryService<CompanyContactPerson> companyContactPersonsService)
    {
        _context = context;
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

    public async Task<PageData<Company>> GetAllCompanies(PaginationModel pagination, GetCompaniesFilter filter, CancellationToken token = default)
    {
        Expression<Func<Company, bool>> query_filter = BuildFilterParams(filter);
        return await _repositoryService.GetPagedAsync(
                                pagination, query_filter,
                                query => query.ExtendCompanyIncludes(),
                                pagination.SortBy, token);
    }
    private static Expression<Func<Company, bool>> BuildFilterParams(GetCompaniesFilter filter)
    {
        if (filter == null || !filter.MustApplyFilter())
            return null;

        //if (filter == null)
        //    return null;

        Expression<Func<Company, bool>> predicate = e => true;

        if (filter.CompanyId.HasValue && filter.CompanyId.Value != Guid.Empty)
        {
            predicate = predicate.And(e => e.Id == filter.CompanyId.Value);
        }

        if (!string.IsNullOrEmpty(filter.TryMatch))
        {
            predicate = predicate.And(e =>
                e.BusinessCategory.Contains(filter.TryMatch) ||
                e.CompanyName.Contains(filter.TryMatch) ||
                e.TradingAs.Contains(filter.TryMatch) ||
                e.CKRegNo.Contains(filter.TryMatch) ||
                e.VatRegNumber.Contains(filter.TryMatch) ||
                (e.RetailerProfile != null && e.RetailerProfile.RetailerId == filter.TryMatch));
        }

        if (!string.IsNullOrEmpty(filter.TradingAs))
        {
            predicate = predicate.And(e => e.TradingAs.Contains(filter.TradingAs));
        }
        if (!string.IsNullOrEmpty(filter.CompanyName))
        {
            predicate = predicate.And(e => e.CompanyName.Contains(filter.CompanyName));
        }
        if (!string.IsNullOrEmpty(filter.BusinessCategory))
        {
            predicate = predicate.And(e => e.BusinessCategory.Contains(filter.BusinessCategory));
        }
        if (!string.IsNullOrEmpty(filter.CKRegNo))
        {
            predicate = predicate.And(e => e.CKRegNo.Contains(filter.CKRegNo));
        }
        if (!string.IsNullOrEmpty(filter.VatRegNumber))
        {
            predicate = predicate.And(e => e.VatRegNumber.Contains(filter.VatRegNumber));
        }
        if (!string.IsNullOrEmpty(filter.RetailerId))
        {
            predicate = predicate.And(e => e.RetailerProfile != null && e.RetailerProfile.RetailerId.Contains(filter.RetailerId));
        }


        return predicate;
    }
    public async Task<Company> GetCompanyById(Guid id)
        => await _repositoryService.GetByKeyAsync(filter: e => e.Id == id, includeFunc: query => query.ExtendCompanyIncludes());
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