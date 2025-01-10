using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.Extensions;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using Microsoft.EntityFrameworkCore;
using OMS.WMS.Company.Data.Filters;
using OMS.WMS.Data;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace OMS.WMS.Company.Service.Core.Implementation;

public class RegionService : IRegionService
{
    private readonly IRepositoryService<Region> _regionRepository;
    private readonly OMSWMSDbContext _context;
    public RegionService(IRepositoryService<Region> regionRepository, OMSWMSDbContext context)
    {
        _regionRepository = regionRepository;
        _context = context;
    }

    public async Task<Region> GetRegionById(Guid regionId)
        => await _regionRepository.GetSingleAsync(filter: x => x.Id == regionId);

    public async Task<PageData<Region>> GetRegions(PaginationModel pagination)
        => await _regionRepository.GetPagedAsync(pagination: pagination, filter: x => x.IsActive);

    public async Task<PageData<Region>> GetAllRegions(PaginationModel pagination, GetRegionsFilter filter, CancellationToken token = default)
    {
        Expression<Func<Region, bool>> query_filter = BuildFilterParams(filter);
        return await _regionRepository.GetPagedAsync(
                                pagination, query_filter,
                                query => query.ExtendRegionsIncludes(),
                                pagination.SortBy, token);
    }
    public async Task<IEnumerable<Region>> GetAllActiveRegions()
        => await _regionRepository.GetAsync(filter: e => e.IsActive);

    public async Task<IEnumerable<Region>> GetAllActivePrimaryRegions()
        => await _regionRepository.GetAsync(filter: e => e.IsActive && e.IsPrimary);

    private static Expression<Func<Region, bool>> BuildFilterParams(GetRegionsFilter filter)
    {
        if (filter == null || !filter.MustApplyFilter())
            return null;

        Expression<Func<Region, bool>> predicate = e => true;

        if (filter.CountryId.HasValue && filter.CountryId.Value != null)
        {
            predicate = predicate.And(e => e.CountryId == filter.CountryId.Value);
        }

        if (filter.ProvinceId.HasValue && filter.ProvinceId.Value != null)
        {
            predicate = predicate.And(e => e.ProvinceId == filter.ProvinceId.Value);
        }

        if (!string.IsNullOrEmpty(filter.TryMatch))
        {
            predicate = predicate.And(e =>
                e.Description.Contains(filter.TryMatch));
        }

        if (!string.IsNullOrEmpty(filter.Code))
        {
            predicate = predicate.And(e => e.Code.Contains(filter.Code));
        }

        if (!string.IsNullOrEmpty(filter.Description))
        {
            predicate = predicate.And(e => e.Description.Contains(filter.Description));
        }

        if (!string.IsNullOrEmpty(filter.MagisterialDistrict))
        {
            predicate = predicate.And(e => e.MagisterialDistrict.Contains(filter.MagisterialDistrict));
        }

        if (filter.IsActive.HasValue && filter.IsActive.Value != null)
        {
            predicate = predicate.And(e => e.IsActive == filter.IsActive.Value);
        }

        return predicate;
    }
}
