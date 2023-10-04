using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services;
using Microsoft.EntityFrameworkCore;
using OMS.WMS.Data;
using OMS.WMS.Warehouse.Data.Models.Requests.Warehouses;
using OMS.WMS.WareHouse.Service.Core.Interfaces;

namespace OMS.WMS.WareHouse.Service.Core.Implementation;

public class WarehouseService : IWarehouseService
{
    private readonly OMSWMSDbContext _context;
    private readonly IRepositoryService<BuildingBlocks.Domain.Entities.Warehouse> _repositoryService;
    private readonly IRepositoryService<MobileWarehouse> _mobileRepositoryService;

    public WarehouseService(IRepositoryService<BuildingBlocks.Domain.Entities.Warehouse> repositoryService,
                        OMSWMSDbContext ctxt, IRepositoryService<MobileWarehouse> mobileRepositoryService)
    {
        _context = ctxt;
        _repositoryService = repositoryService;
        _mobileRepositoryService = mobileRepositoryService;
    }

    public async Task<BuildingBlocks.Domain.Entities.Warehouse> CreateWarehouse(BuildingBlocks.Domain.Entities.Warehouse warehouse)
    {
        BuildingBlocks.Domain.Entities.Warehouse? warehouseResponse = null;
        var result = await _repositoryService.InsertAsync(warehouse);
        if (result.IsNull())
            return warehouseResponse;
        return result;
    }

    public async Task<Tuple<List<BuildingBlocks.Domain.Entities.Warehouse>, int>> GetAllWarehouses(int page, int pageSize, WarehouseFilters warehouseFilters)
    {
        var response = _context.Warehouses.AsQueryable();
        if (warehouseFilters.CompanyId != null)
            response = response.Where(x => x.CompanyId == warehouseFilters.CompanyId);

        if (warehouseFilters.WarehouseId != null)
            response = response.Where(x => x.Id == warehouseFilters.WarehouseId);

        response = response.Where(e => e.IsActive == warehouseFilters.Status);

        var itemCount = await response.CountAsync();        
        var result = await response.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return Tuple.Create(result, itemCount); 
    }

    public async Task<BuildingBlocks.Domain.Entities.Warehouse> GetWarehouse(Guid id, Guid companyId)
    {
        BuildingBlocks.Domain.Entities.Warehouse? warehouse = null;
        var result = await _repositoryService.GetAsync(x => x.Id == id && x.CompanyId == companyId);
        if (result.IsNull())
            return warehouse;
        return result;
    }

    public async Task<IEnumerable<BuildingBlocks.Domain.Entities.Warehouse>> GetWarehousesByCompanyId(int page, int pageSize, Guid companyId)
    {
        var response = _context.Warehouses.AsQueryable();

        response.Where(x => x.CompanyId == companyId);
        response.Skip((page - 1) * pageSize)
        .Take(pageSize);

        return await response.ToArrayAsync();
    }

    public async Task<BuildingBlocks.Domain.Entities.Warehouse> GetWarehouseByGps(string gpsLocation, Guid companyId)
    {
        BuildingBlocks.Domain.Entities.Warehouse warehouse = null;
        var result = await _repositoryService.GetAsync(x => x.GPSLocation == gpsLocation && x.CompanyId == companyId);
        if (result.IsNull())
            return warehouse;
        return result;
    }

    public async Task<bool> UpdateWarehouse(BuildingBlocks.Domain.Entities.Warehouse warehouse)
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
        var result = await _mobileRepositoryService.GetAsync(x => x.WarehouseId == warehouseId && x.RegistrationNo == registrationNo);
        if (result.IsNull())
            return mobileWarehouse;
        return result;
    }

    public async Task<bool> UpdateMobileWarehouse(MobileWarehouse warehouse)
    => await _mobileRepositoryService.UpdateAsync(warehouse);

    public async Task<BuildingBlocks.Domain.Entities.Warehouse> GetWarehouseById(Guid id)
    {
        BuildingBlocks.Domain.Entities.Warehouse? warehouse = null;
        var result = await _repositoryService.GetAsync(x => x.Id == id);
        if (result.IsNull())
            return warehouse;
        return result;
    }
}