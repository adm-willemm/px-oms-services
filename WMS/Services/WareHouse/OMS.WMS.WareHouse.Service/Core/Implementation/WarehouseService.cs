
using System.Linq.Expressions;

namespace OMS.WMS.WareHouse.Service.Core.Implementation;

using BuildingBlocks.Infrastructure.Extensions;
using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services;
using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;

using OMS.WMS.WareHouse.Service.Core.Interfaces;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Domain.Filters;
using System.Collections.Generic;
using System.ComponentModel.Design;

public class WarehouseService : IWarehouseService
{
    private readonly IRepositoryService<Warehouse> _repositoryService;

    public WarehouseService(IRepositoryService<Warehouse> repositoryService)
    {
        _repositoryService = repositoryService;
    }

    public async Task<Warehouse> CreateWarehouse(Warehouse warehouse)
       => await _repositoryService.InsertAsync(warehouse);

    public async Task<PageData<Warehouse>> GetAllWarehouses(PaginationModel paginationModel, GetWarehousesFilter filter)
    {
        Expression<Func<Warehouse, bool>> query_filter = BuildFilterParams(filter);
        return await _repositoryService.GetPagedAsync(paginationModel, query_filter, query => query.ExtendLeanWarehouseIncludes(),
                                                        paginationModel.SortBy);
    }
    private static Expression<Func<Warehouse, bool>> BuildFilterParams(GetWarehousesFilter filter)
    {
        if (filter == null || !filter.MustApplyFilter())
            return null;

        //if (filter == null)
        //    return null;

        Expression<Func<Warehouse, bool>> predicate = e => true;

        if (!filter.CurrentUserId.Equals(Guid.Empty))
        {
            predicate = predicate.And(e => e.PersonWarehouseAccess.Any(pc => pc.ids_usr_sub == filter.CurrentUserId));
        }

        if (filter.WarehouseId.Length > 0 && filter.WarehouseId.All(e => !e.Equals(Guid.Empty)))
        {
            predicate = predicate.And(e => filter.WarehouseId.Contains(e.Id));
        }

        if (filter.ReferenceId.HasValue && filter.ReferenceId.Value != Guid.Empty)
        {
            predicate = predicate.And(e => e.Id == filter.ReferenceId.Value);
        }

        if (filter.CompanyId.HasValue && filter.CompanyId.Value != Guid.Empty)
        {
            predicate = predicate.And(e => e.CompanyId == filter.CompanyId.Value);
        }

        if (filter.RegionId.HasValue && filter.RegionId.Value != Guid.Empty)
        {
            predicate = predicate.And(e => e.RegionId == filter.RegionId.Value);
        }

        if (filter.WarehouseTypeId.HasValue && filter.WarehouseTypeId.Value > 0)
        {
            predicate = predicate.And(e => e.WarehouseTypeId == filter.WarehouseTypeId.Value);
        }

        if (filter.IsActive.HasValue)
        {
            predicate = predicate.And(e => e.IsActive == filter.IsActive.Value);
        }

        if (filter.IsDeleted.HasValue)
        {
            predicate = predicate.And(e => e.IsDeleted == filter.IsDeleted.Value);
        }

        if (filter.CanReceivePR.HasValue)
        {
            predicate = predicate.And(e => e.CanReceivePR == filter.CanReceivePR.Value);
        }

        if (filter.CanReceive.HasValue)
        {
            predicate = predicate.And(e => e.CanReceive == filter.CanReceive.Value);
        }

        if (filter.CanDispatch.HasValue)
        {
            predicate = predicate.And(e => e.CanDispatch == filter.CanDispatch.Value);
        }

        if (filter.AllowBuyInto.HasValue)
        {
            predicate = predicate.And(e => e.AllowBuyInto == filter.AllowBuyInto.Value);
        }

        if (filter.AllowSellFrom.HasValue)
        {
            predicate = predicate.And(e => e.AllowSellFrom == filter.AllowSellFrom.Value);
        }

        if (filter.AllowNegativeStock.HasValue)
        {
            predicate = predicate.And(e => e.AllowNegativeStock == filter.AllowNegativeStock.Value);
        }

        if (filter.AllowBinLocations.HasValue)
        {
            predicate = predicate.And(e => e.AllowBinLocations == filter.AllowBinLocations.Value);
        }

        if (!string.IsNullOrEmpty(filter.TryMatch))
        {
            predicate = predicate.And(e =>
                            e.Code.Contains(filter.TryMatch) ||
                e.Description.Contains(filter.TryMatch) ||
                e.Region!=null && e.Region.Code.Contains(filter.TryMatch) ||
                e.Region!=null && e.Region.Description.Contains(filter.TryMatch));
        }

        if (!string.IsNullOrEmpty(filter.Code))
        {
            predicate = predicate.And(e => e.Code.Contains(filter.Code));
        }

        if (!string.IsNullOrEmpty(filter.Description))
        {
            predicate = predicate.And(e => e.Description.Contains(filter.Description));
        }

        if (!string.IsNullOrEmpty(filter.CompanyName))
        {
            predicate = predicate.And(e => e.Company != null && e.Company.CompanyName.Contains(filter.CompanyName));
        }

        if (!string.IsNullOrEmpty(filter.RegionName))
        {
            predicate = predicate.And(e => e.Region != null && e.Region.Description.Contains(filter.RegionName));
        }

        if (filter.ProvinceId.HasValue && filter.ProvinceId.Value > 0)
        {
            predicate = predicate.And(e => e.Region.Province != null && e.Region.Province.Id == filter.ProvinceId.Value);
        }

        if (!string.IsNullOrEmpty(filter.RetailerId))
        {
            predicate = predicate.And(e => e.Company != null && e.Company.RetailerProfile != null && e.Company.RetailerProfile.RetailerId == filter.RetailerId);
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

    public async Task<Warehouse> GetWarehouseByGps(string gpsLocation)
    => await _repositoryService.GetSingleAsync(filter: x => x.GPSLocation == gpsLocation);

    public async Task<bool> UpdateWarehouse(Warehouse warehouse)
    => await _repositoryService.UpdateAsync(warehouse);       
    
    public async Task<Warehouse> GetWarehouseById(Guid id)      
    => await _repositoryService.GetSingleAsync(filter: x => x.Id == id, includeFunc: query => query.ExtendWarehouseIncludes());

    public async Task<List<Warehouse>> GetChildWarehousesByParentId(Guid parentId)
    => await _repositoryService.GetAsync(filter: x => x.ParentWarehouseId == parentId, query => query.ExtendWarehouseIncludes());

    public async Task<Warehouse> GetParentWarehouseByChildId(Guid childId)
    {
        var childWarehouse = await _repositoryService.GetByKeyAsync(filter: x => x.Id == childId);
        var parentWarehouseId = childWarehouse.ParentWarehouseId;

        if (parentWarehouseId != null)
        {
            return await _repositoryService.GetByKeyAsync(filter: x => x.Id == parentWarehouseId, query => query.ExtendWarehouseIncludes());
        }

       return null;
    }
}