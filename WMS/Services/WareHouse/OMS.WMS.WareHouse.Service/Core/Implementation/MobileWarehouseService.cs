using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services;
using OMS.WMS.WareHouse.Service.Core.Interfaces;

namespace OMS.WMS.WareHouse.Service.Core.Implementation;

public class MobileWarehouseService : IMobileWarehouseService
{
    private readonly IRepositoryService<MobileWarehouse> _mobileRepositoryService;
    public MobileWarehouseService(IRepositoryService<MobileWarehouse> mobileRepositoryService)
    {
        _mobileRepositoryService = mobileRepositoryService; 
    }

    public async Task<MobileWarehouse> CreateMobileWarehouse(MobileWarehouse warehouse)
    {
        MobileWarehouse mobileWarehouse = null;
        var result = await _mobileRepositoryService.InsertAsync(warehouse);
        if (result.IsNull())
            return mobileWarehouse;
        return result;
    }

    public async Task<MobileWarehouse> GetMobileWarehouse(Guid warehouseId, string registrationNo)
    {
        MobileWarehouse mobileWarehouse = null;
        var result = await _mobileRepositoryService.GetSingleAsync(filter: x => x.WarehouseId == warehouseId && x.RegistrationNo == registrationNo);
        if (result.IsNull())
            return mobileWarehouse;
        return result;
    }

    public async Task<MobileWarehouse> GetMobileWarehouse(Guid warehouseId, Guid personId)
    {
        MobileWarehouse mobileWarehouse = null;
        var result = await _mobileRepositoryService.GetSingleAsync(filter: x => x.WarehouseId == warehouseId && x.PersonId == personId);
        if (result.IsNull())
            return mobileWarehouse;
        return result;
    }

    public async Task<bool> UpdateMobileWarehouse(MobileWarehouse warehouse)
    => await _mobileRepositoryService.UpdateAsync(warehouse);
}
