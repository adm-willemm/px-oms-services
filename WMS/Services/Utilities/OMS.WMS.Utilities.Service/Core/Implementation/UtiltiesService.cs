using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;
using Microsoft.EntityFrameworkCore;
using OMS.WMS.Data;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Filters;
using Microsoft.AspNetCore.Mvc.RazorPages;
using BuildingBlocks.Domain.Entities;
using OMS.WMS.Company.Service.Core.Interfaces;
using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services;
using System.Linq.Expressions;
using System.Diagnostics.Metrics;

namespace OMS.WMS.Company.Service.Core.Implementation;

public class UtiltiesService : IUtilitiesService
{
    private readonly IRepositoryService<Currency> _repository;
    private readonly IRepositoryService<District> _repositoryDistrict;
    private readonly IRepositoryService<VATType> _repositoryVATTypes;
    private readonly IRepositoryService<B2BChannel> _repositoryB2BChannels;
    private readonly IRepositoryService<BusinessDay> _repositoryBusinessDays;
    private readonly IRepositoryService<SalesArea> _repositorySalesAreas; 
    private readonly IRepositoryService<TemplateName> _repositoryTemplateNames;
    private readonly IRepositoryService<WHTClass> _repositoryWHTClass;

    private readonly IRepositoryService<GroupOption> _repositoryGroupOptions;
    private readonly IRepositoryService<KeyAccountOption> _repositoryKeyAccountOptions;
    private readonly IRepositoryService<TellerSST> _repositoryTellerSSTs;
    public UtiltiesService(IRepositoryService<Currency> repository, IRepositoryService<District> repositoryDistrict,
        IRepositoryService<VATType> repositoryVATTypes, IRepositoryService<B2BChannel> repositoryB2BChannels,
        IRepositoryService<BusinessDay> repositoryBusinessDays, IRepositoryService<SalesArea> repositorySalesAreas,
        IRepositoryService<TemplateName> repositoryTemplateNames, IRepositoryService<WHTClass> repositoryWHTClass,
        IRepositoryService<GroupOption> repositoryGroupOptions, IRepositoryService<KeyAccountOption> repositoryKeyAccountOptions,
        IRepositoryService<TellerSST> repositoryTellerSSTs)
    {        
        _repository = repository;
        _repositoryDistrict = repositoryDistrict;
        _repositoryVATTypes = repositoryVATTypes;
        _repositoryB2BChannels = repositoryB2BChannels;
        _repositoryBusinessDays = repositoryBusinessDays;
        _repositorySalesAreas = repositorySalesAreas;
        _repositoryTemplateNames = repositoryTemplateNames;
        _repositoryWHTClass = repositoryWHTClass;
        _repositoryGroupOptions = repositoryGroupOptions;
        _repositoryKeyAccountOptions = repositoryKeyAccountOptions;
        _repositoryTellerSSTs = repositoryTellerSSTs;
    }

    public async Task<IEnumerable<Currency>> GetCurrencies()
    => await _repository.GetAsync(filter: x => x.IsActive);

    public async Task<PageData<District>> GetMagisterialDistricts(PaginationModel pagination, GetMagisterialDistrictsFilter filter, CancellationToken token = default)
    {
        Expression<Func<District, bool>> query_filter = BuildFilterParams(filter);
        return await _repositoryDistrict.GetPagedAsync(
                                pagination, query_filter,
                                query => query,
                                ((pagination.SortBy != string.Empty) ? pagination.SortBy : "Description"), token);
    }
    private static Expression<Func<District, bool>> BuildFilterParams(GetMagisterialDistrictsFilter filter)
    {
        if (filter == null || !filter.MustApplyFilter())
            return null;

        //if (filter == null)
        //    return null;

        Expression<Func<District, bool>> predicate = e => true;

        if (!string.IsNullOrEmpty(filter.TryMatch))
        {
            predicate = predicate.And(e =>

                e.Description.Contains(filter.TryMatch) ||
                e.Code.Contains(filter.TryMatch));
        }

        if (filter.IsActive.HasValue)
        {
            predicate = predicate.And(e => e.IsActive == filter.IsActive.Value);
        }

        if (filter.IsDistrict.HasValue)
        {
            predicate = predicate.And(e => e.IsDistrict == filter.IsDistrict.Value);
        }

        if (filter.IsMetro.HasValue)
        {
            predicate = predicate.And(e => e.IsMetro == filter.IsMetro.Value);
        }

        if (!string.IsNullOrEmpty(filter.Code))
        {
            predicate = predicate.And(e => e.Code.Contains(filter.Code));
        }

        if (!string.IsNullOrEmpty(filter.Description))
        {
            predicate = predicate.And(e => e.Description.Contains(filter.Description));
        }

        if (!string.IsNullOrEmpty(filter.Seat))
        {
            predicate = predicate.And(e => e.Seat.Contains(filter.Seat));
        }

        if (!string.IsNullOrEmpty(filter.MIIFClass))
        {
            predicate = predicate.And(e => e.MIIFClass.Contains(filter.MIIFClass));
        }

        if (!string.IsNullOrEmpty(filter.Description))
        {
            predicate = predicate.And(e => e.Description.Contains(filter.Description));
        }

        if (filter.Area.HasValue)
        {
            predicate = predicate.And(e => e.Area == filter.Area.Value);
        }

        if (filter.Population.HasValue)
        {
            predicate = predicate.And(e => e.Population == filter.Population.Value);
        }

        if (filter.Density.HasValue)
        {
            predicate = predicate.And(e => e.Density == filter.Density.Value);
        }

        if (filter.ProvinceId.HasValue && (filter.ProvinceId.Value > 0))
        {
            predicate = predicate.And(e => e.ProvinceId == filter.ProvinceId.Value);
        }

        if (filter.ParentDistrictId.HasValue && (filter.ParentDistrictId.Value > 0))
        {
            predicate = predicate.And(e => e.ParentDistrictId == filter.ParentDistrictId.Value);
        }

        return predicate;
    }

    public async Task<IEnumerable<VATType>> GetVATTypes()
    => await _repositoryVATTypes.GetAsync(filter: c => c.IsActive);

    public async Task<IEnumerable<B2BChannel>> GetB2BChannels()
   => await _repositoryB2BChannels.GetAsync(filter: c => c.IsActive);

    public async Task<IEnumerable<BusinessDay>> GetBusinessDays()
   => await _repositoryBusinessDays.GetAsync(filter: c => c.IsActive.Value);

    public async Task<IEnumerable<SalesArea>> GetSalesAreas()
   => await _repositorySalesAreas.GetAsync(filter: c => c.IsActive);

    public async Task<IEnumerable<TemplateName>> GetTemplateNames()
   => await _repositoryTemplateNames.GetAsync(filter: c => c.IsActive);

    public async Task<IEnumerable<WHTClass>> GetWHTClasses()
   => await _repositoryWHTClass.GetAsync(filter: c => c.IsActive, query => query.Include(c => c.WHTType));

    public async Task<IEnumerable<GroupOption>> GetGroupOptions()
    => await _repositoryGroupOptions.GetAsync(filter: c => c.Description != null);

    public async Task<IEnumerable<KeyAccountOption>> GetKeyAccountOptions()
   => await _repositoryKeyAccountOptions.GetAsync(filter: c => c.Description != null);

    public async Task<IEnumerable<TellerSST>> GetTellerSSTs()
   => await _repositoryTellerSSTs.GetAsync(filter: c => c.Name != null);

}