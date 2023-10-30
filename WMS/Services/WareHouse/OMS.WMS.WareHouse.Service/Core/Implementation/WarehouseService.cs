using BuildingBlocks.Infrastructure.Extensions;
using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services;
using OMS.WMS.WareHouse.Service.Core.Interfaces;

namespace OMS.WMS.WareHouse.Service.Core.Implementation;
using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using System.Linq.Expressions;

public class WarehouseService : IWarehouseService
{
    private readonly IRepositoryService<Warehouse> _repositoryService;

    public WarehouseService(IRepositoryService<Warehouse> repositoryService)
    {
        _repositoryService = repositoryService;
    }

    public async Task<Warehouse> CreateWarehouse(Warehouse warehouse)
       => await _repositoryService.InsertAsync(warehouse);

    public async Task<PageData<Warehouse>> GetAllWarehouses(PaginationModel paginationModel, GetWarehousesFilter getWarehousesFilter)
    {
        Expression<Func<Warehouse, bool>> query_filter = null;
        if (getWarehousesFilter.IsActive.HasValue)
             query_filter = e => e.IsActive == getWarehousesFilter.IsActive;    
        return await _repositoryService.GetPagedAsync(paginationModel, query_filter, query => query.ExtendWarehouseIncludes());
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