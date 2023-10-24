using BuildingBlocks.Domain.Entities;

namespace OMS.WMS.WareHouse.Service.Core.Interfaces;

public interface IMobileWarehouseService
{
    Task<MobileWarehouse> CreateMobileWarehouse(MobileWarehouse warehouse);
    Task<MobileWarehouse> GetMobileWarehouse(Guid warehouseId, string registrationNo);
    Task<MobileWarehouse> GetMobileWarehouse(Guid warehouseId, Guid personId);
    Task<bool> UpdateMobileWarehouse(MobileWarehouse warehouse);
}
