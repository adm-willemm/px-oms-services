using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.Extensions;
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