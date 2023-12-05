
using System.Linq.Expressions;

namespace OMS.WMS.WareHouse.Service.Core.Implementation;

using BuildingBlocks.Infrastructure.Extensions;
using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services;
using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;

using OMS.WMS.WareHouse.Service.Core.Interfaces;
using BuildingBlocks.Infrastructure.ExtensionsManager;

public class WarehouseService : IWarehouseService
{
    private readonly IRepositoryService<Warehouse> _repositoryService;

    public WarehouseService(IRepositoryService<Warehouse> repositoryService)
    {
        _repositoryService = repositoryService;
    }

    public async Task<Warehouse> CreateWarehouse(Warehouse warehouse)
       => await _repositoryService.InsertAsync(warehouse);

    public async Task<PageData<Warehouse>> GetAllWarehouses(PaginationModel paginationModel, BaseFilter filter)
    {
        Expression<Func<Warehouse, bool>> query_filter = BuildFilterParams(filter);
        return await _repositoryService.GetPagedAsync(paginationModel, query_filter, query => query.ExtendWarehouseIncludes());
    }
    private static Expression<Func<Warehouse, bool>> BuildFilterParams(BaseFilter filter)
    {
        if (filter == null || !filter.MustApplyFilter())
            return null;

        //if (filter == null)
        //    return null;

        Expression<Func<Warehouse, bool>> predicate = e => true;

        if (filter.ReferenceId.HasValue && filter.ReferenceId.Value != Guid.Empty)
        {
            predicate = predicate.And(e => e.Id == filter.ReferenceId.Value);
        }
        if(filter.IsActive.HasValue)
        {
            predicate = predicate.And(e => e.IsActive == filter.IsActive.Value);
        }
        if (!string.IsNullOrEmpty(filter.TryMatch))
        {
            predicate = predicate.And(e =>
                            e.Code.Contains(filter.TryMatch) ||
                e.Description.Contains(filter.TryMatch) ||
                e.Region!=null && e.Region.Code.Contains(filter.TryMatch) ||
                e.Region!=null && e.Region.Description.Contains(filter.TryMatch));
        }

        return predicate;
    }

    public async Task<Warehouse> GetWarehouse(Guid id, Guid companyId)
    => await _repositoryService.GetSingleAsync(filter: x => x.Id == id && x.CompanyId == companyId);

    public async Task<PageData<Warehouse>> GetWarehousesByCompanyId(PaginationModel paginationModel, Guid companyId)
    {
        Expression<Func<Warehouse, bool>> query_filter = null;
        query_filter = e => e.CompanyId == companyId;
        return await _repositoryService.GetPagedAsync(paginationModel, query_filter, query => query.ExtendWarehouseIncludes());
    }

    public async Task<Warehouse> GetWarehouseByGps(string gpsLocation, Guid companyId)
    => await _repositoryService.GetSingleAsync(filter: x => x.GPSLocation == gpsLocation && x.CompanyId == companyId);

    public async Task<bool> UpdateWarehouse(Warehouse warehouse)
    => await _repositoryService.UpdateAsync(warehouse);       
    
    public async Task<Warehouse> GetWarehouseById(Guid id)      
    => await _repositoryService.GetSingleAsync(filter: x => x.Id == id);
}