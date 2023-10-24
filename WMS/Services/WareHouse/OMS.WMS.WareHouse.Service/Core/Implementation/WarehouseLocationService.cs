using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services;
using Microsoft.EntityFrameworkCore;
using OMS.WMS.Data;
using OMS.WMS.WareHouse.Service.Core.Interfaces;

namespace OMS.WMS.WareHouse.Service.Core.Implementation;

public class WarehouseLocationService : IWarehouseLocationService
{
    private readonly OMSWMSDbContext _dbContext;
    private readonly IRepositoryService<WarehouseLocation> _repositoryService;
    public WarehouseLocationService(OMSWMSDbContext dbContext, IRepositoryService<WarehouseLocation> repositoryService)
    {
        _dbContext = dbContext;
        _repositoryService = repositoryService;
    }

    public async Task<WarehouseLocation> CreateWareHouseLocation(WarehouseLocation warehouseLocation)
    {
        WarehouseLocation warehouse = null;
        var result = await _repositoryService.InsertAsync(warehouse);
        if (result.IsNull())
            return warehouse;
        return result;
    }

    public async Task<IEnumerable<WarehouseLocation>> GetAllWareHouseLocations(int page, int pageSize)
    {
        var response = _dbContext.WarehouseLocations.AsQueryable();
        response.Skip((page - 1) * pageSize)
        .Take(pageSize);
        return await response.ToArrayAsync();
    }

    public async Task<WarehouseLocation> GetWareHouseLocationById(Guid id)
    {
        WarehouseLocation warehouse = null;
        var result = await _repositoryService.GetSingleAsync(filter: x => x.Id == id);
        if (result.IsNull())
            return warehouse;
        return result;
    }

    public async Task<WarehouseLocation> GetWarehouseLocationByBinNumber(Guid warehouseId, string binNumber)
    {
        WarehouseLocation warehouse = null;
        var result = await _repositoryService.GetSingleAsync(filter: x => x.BinNumber == binNumber && x.WarehouseId == warehouseId);
        if (result.IsNull())
            return warehouse;
        return result;
    }

    public async Task<WarehouseLocation> GetWarehouseLocationByStore(Guid warehouseId, string store)
    {
        WarehouseLocation warehouse = null;
        var result = await _repositoryService.GetSingleAsync(filter: x => x.Store == store && x.WarehouseId == warehouseId);
        if (result.IsNull())
            return warehouse;
        return result;
    }

    public async Task<IEnumerable<WarehouseLocation>> GetWarehouseLocationByWarehouseId(Guid warehouseId, int page, int pageSize)
    {
        var response = _dbContext.WarehouseLocations.AsQueryable();
        response.Where(x => x.WarehouseId == warehouseId);
        response.Skip((page - 1) * pageSize)
        .Take(pageSize);
        return await response.ToArrayAsync();
    }

    public async Task<bool> UpdateWareHouseLocation(WarehouseLocation warehouseLocation)
    => await _repositoryService.UpdateAsync(warehouseLocation);

    public async Task<WarehouseLocation> GetWareHouseLocation(Guid id, Guid wareHouseId)
    {
        WarehouseLocation warehouse = null;
        var result = await _repositoryService.GetSingleAsync(filter: x => x.Id == id && x.WarehouseId == wareHouseId);
        if (result.IsNull())
            return warehouse;
        return result;
    }
}