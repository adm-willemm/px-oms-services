using BuildingBlocks.Infrastructure.Extensions;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services;
using OMS.WMS.Data;
using OMS.WMS.WareHouse.Service.Core.Interfaces;

namespace OMS.WMS.WareHouse.Service.Core.Implementation;
using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using System.Linq.Expressions;

public class WarehouseService : IWarehouseService
{
    private readonly OMSWMSDbContext _context;
    private readonly IRepositoryService<Warehouse> _repositoryService;
    private readonly IRepositoryService<MobileWarehouse> _mobileRepositoryService;

    public WarehouseService(IRepositoryService<Warehouse> repositoryService,
                        OMSWMSDbContext ctxt, IRepositoryService<MobileWarehouse> mobileRepositoryService)
    {
        _context = ctxt;
        _repositoryService = repositoryService;
        _mobileRepositoryService = mobileRepositoryService;
    }

    public async Task<Warehouse> CreateWarehouse(Warehouse warehouse)
    {
        Warehouse? warehouseResponse = null;
        var result = await _repositoryService.InsertAsync(warehouse);
        if (result.IsNull())
            return warehouseResponse;
        return result;
    }

    public async Task<PageData<Warehouse>> GetAllWarehouses(PaginationModel paginationModel, GetWarehousesFilter getWarehousesFilter)
    {
        Expression<Func<Warehouse, bool>> query_filter = null;
        if (getWarehousesFilter.IsActive.HasValue)
             query_filter = e => e.IsActive == getWarehousesFilter.IsActive;       

        return await _repositoryService.GetAsync(paginationModel, query_filter, query => query.ExtendWarehouseIncludes());
    }

    public async Task<Warehouse> GetWarehouse(Guid id, Guid companyId)
    {
        Warehouse? warehouse = null;
        var result = await _repositoryService.GetSingleAsync(filter: x => x.Id == id && x.CompanyId == companyId);
        if (result.IsNull())
            return warehouse;
        return result;
    }

    public async Task<PageData<Warehouse>> GetWarehousesByCompanyId(PaginationModel paginationModel, Guid companyId)
    {
        Expression<Func<Warehouse, bool>> query_filter = null;
        query_filter = e => e.CompanyId == companyId;

        return await _repositoryService.GetAsync(paginationModel, query_filter, query => query.ExtendWarehouseIncludes());
    }

    public async Task<Warehouse> GetWarehouseByGps(string gpsLocation, Guid companyId)
    {
        Warehouse warehouse = null;
        var result = await _repositoryService.GetSingleAsync(filter: x => x.GPSLocation == gpsLocation && x.CompanyId == companyId);
        if (result.IsNull())
            return warehouse;
        return result;
    }

    public async Task<bool> UpdateWarehouse(Warehouse warehouse)
    => await _repositoryService.UpdateAsync(warehouse);

    public async Task<MobileWarehouse> CreateMobileWarehouse(MobileWarehouse warehouse)
    {
        MobileWarehouse? mobileWarehouse = null;
        var result = await _mobileRepositoryService.InsertAsync(warehouse);
        if (result.IsNull())
            return mobileWarehouse;
        return result;
    }

    public async Task<MobileWarehouse> GetMobileWarehouse(Guid warehouseId, string registrationNo)
    {
        MobileWarehouse? mobileWarehouse = null;
        var result = await _mobileRepositoryService.GetSingleAsync(filter: x => x.WarehouseId == warehouseId && x.RegistrationNo == registrationNo);
        if (result.IsNull())
            return mobileWarehouse;
        return result;
    }

    public async Task<bool> UpdateMobileWarehouse(MobileWarehouse warehouse)
    => await _mobileRepositoryService.UpdateAsync(warehouse);

    public async Task<Warehouse> GetWarehouseById(Guid id)
    {
        Warehouse? warehouse = null;
        var result = await _repositoryService.GetSingleAsync(filter: x => x.Id == id);
        if (result.IsNull())
            return warehouse;
        return result;
    }
}