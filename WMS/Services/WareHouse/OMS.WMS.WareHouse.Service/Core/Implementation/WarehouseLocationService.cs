using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Filters;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.Extensions;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services;
using OMS.WMS.WareHouse.Service.Core.Interfaces;
using System.Linq.Expressions;

namespace OMS.WMS.WareHouse.Service.Core.Implementation;

public class WarehouseLocationService : IWarehouseLocationService
{
    private readonly IRepositoryService<WarehouseLocation> _repositoryService;
    public WarehouseLocationService(IRepositoryService<WarehouseLocation> repositoryService)
    {
        _repositoryService = repositoryService;
    }

    public async Task<WarehouseLocation> CreateWareHouseLocation(WarehouseLocation warehouseLocation)
    => await _repositoryService.InsertAsync(warehouseLocation);         

    public async Task<PageData<WarehouseLocation>> GetAllWareHouseLocations(PaginationModel paginationModel)
    {
        Expression<Func<WarehouseLocation, bool>> query_filter = null;
        return await _repositoryService.GetPagedAsync(paginationModel, query_filter, query => query.ExtendWarehouseLocationIncludes());        
    }

    public async Task<PageData<BuildingBlocks.Domain.Entities.WarehouseLocation>> GetAllWareHouseLocations(PaginationModel pagination, GetWarehouseLocationsFilter filter)
    {
        Expression<Func<BuildingBlocks.Domain.Entities.WarehouseLocation, bool>> query_filter = BuildFilterParams(filter);
        return await this._repositoryService.GetPagedAsync(
                                pagination, query_filter,
                                query => query.ExtendWarehouseLocationsIncludes(),
                                pagination.SortBy);
    }

    private static Expression<Func<BuildingBlocks.Domain.Entities.WarehouseLocation, bool>> BuildFilterParams(GetWarehouseLocationsFilter filter)
    {
        if (filter == null || !filter.MustApplyFilter())
            return null;

        Expression<Func<BuildingBlocks.Domain.Entities.WarehouseLocation, bool>> predicate = e => true;

        if (filter.WarehouseId.HasValue && filter.WarehouseId.Value != null)
        {
            predicate = predicate.And(e => e.WarehouseId == filter.WarehouseId.Value);
        }

        if (filter.WarehouseLocationId.HasValue && filter.WarehouseLocationId.Value != null)
        {
            predicate = predicate.And(e => e.Id == filter.WarehouseLocationId.Value);
        }

        if (!string.IsNullOrEmpty(filter.WarehouseName))
        {
            predicate = predicate.And(e => e.Warehouse.Description.Contains(filter.WarehouseName));
        }

        if (!string.IsNullOrEmpty(filter.TryMatch))
        {
            predicate = predicate.And(e => e.Description.Contains(filter.TryMatch));
        }

        if (!string.IsNullOrEmpty(filter.Description))
        {
            predicate = predicate.And(e => e.Description.Contains(filter.Description));
        }

        if (!string.IsNullOrEmpty(filter.Code))
        {
            predicate = predicate.And(e => e.Code.Contains(filter.Code));
        }

        if (!string.IsNullOrEmpty(filter.Store))
        {
            predicate = predicate.And(e => e.Store.Contains(filter.Store));
        }

        if (!string.IsNullOrEmpty(filter.BinNumber))
        {
            predicate = predicate.And(e => e.BinNumber.Contains(filter.BinNumber));
        }

        if (filter.IsActive.HasValue && filter.IsActive.Value != null)
        {
            predicate = predicate.And(e => e.IsActive == filter.IsActive.Value);
        }

        if (filter.IsDeleted.HasValue && filter.IsDeleted.Value != null)
        {
            predicate = predicate.And(e => e.IsDeleted == filter.IsDeleted.Value);
        }

        return predicate;
    }



    public async Task<WarehouseLocation> GetWareHouseLocationById(Guid id)
    => await _repositoryService.GetSingleAsync(filter: x => x.Id == id);      

    public async Task<WarehouseLocation> GetWarehouseLocationByBinNumber(Guid warehouseId, string binNumber)
    => await _repositoryService.GetSingleAsync(filter: x => x.BinNumber == binNumber && x.WarehouseId == warehouseId);    

    public async Task<WarehouseLocation> GetWarehouseLocationByStore(Guid warehouseId, string store)
    => await _repositoryService.GetSingleAsync(filter: x => x.Store == store && x.WarehouseId == warehouseId);       

    public async Task<PageData<WarehouseLocation>> GetWarehouseLocationByWarehouseId(PaginationModel paginationModel, Guid warehouseId)
    {
        Expression<Func<WarehouseLocation, bool>> query_filter = null;
        query_filter = e => e.WarehouseId == warehouseId;
        return await _repositoryService.GetPagedAsync(paginationModel, query_filter, query => query.ExtendWarehouseLocationIncludes());
    }

    public async Task<bool> UpdateWareHouseLocation(WarehouseLocation warehouseLocation)
    => await _repositoryService.UpdateAsync(warehouseLocation);

    public async Task<WarehouseLocation> GetWareHouseLocation(Guid id, Guid wareHouseId)
    => await _repositoryService.GetSingleAsync(filter: x => x.Id == id && x.WarehouseId == wareHouseId);           
}