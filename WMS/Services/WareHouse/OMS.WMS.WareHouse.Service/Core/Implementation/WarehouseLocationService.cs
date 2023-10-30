using BuildingBlocks.Domain.Entities;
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
    => await _repositoryService.InsertAsync(warehouseLocation);         

    public async Task<IEnumerable<WarehouseLocation>> GetAllWareHouseLocations(int page, int pageSize)
    {
        var response = _dbContext.WarehouseLocations.AsQueryable();
        response.Skip((page - 1) * pageSize)
        .Take(pageSize);
        return await response.ToArrayAsync();
    }

    public async Task<WarehouseLocation> GetWareHouseLocationById(Guid id)
    => await _repositoryService.GetSingleAsync(filter: x => x.Id == id);      

    public async Task<WarehouseLocation> GetWarehouseLocationByBinNumber(Guid warehouseId, string binNumber)
    => await _repositoryService.GetSingleAsync(filter: x => x.BinNumber == binNumber && x.WarehouseId == warehouseId);    

    public async Task<WarehouseLocation> GetWarehouseLocationByStore(Guid warehouseId, string store)
    => await _repositoryService.GetSingleAsync(filter: x => x.Store == store && x.WarehouseId == warehouseId);       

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
    => await _repositoryService.GetSingleAsync(filter: x => x.Id == id && x.WarehouseId == wareHouseId);           
}