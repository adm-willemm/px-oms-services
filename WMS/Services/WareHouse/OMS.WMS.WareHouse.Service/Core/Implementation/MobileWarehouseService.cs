using BuildingBlocks.Domain.Entities;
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
    => await _mobileRepositoryService.InsertAsync(warehouse);

    public async Task<MobileWarehouse> GetMobileWarehouse(Guid warehouseId, string registrationNo)
    => await _mobileRepositoryService.GetSingleAsync(filter: x => x.WarehouseId == warehouseId && x.RegistrationNo == registrationNo);       

    public async Task<MobileWarehouse> GetMobileWarehouse(Guid warehouseId, Guid personId)
    => await _mobileRepositoryService.GetSingleAsync(filter: x => x.WarehouseId == warehouseId && x.PersonId == personId);
    

    public async Task<bool> UpdateMobileWarehouse(MobileWarehouse warehouse)
    => await _mobileRepositoryService.UpdateAsync(warehouse);
}
