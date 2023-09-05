namespace OMS.WMS.WareHouse.Service.Core.Interfaces;

public interface IWarehouseService
{
    Task<IEnumerable<BuildingBlocks.Domain.Entities.Warehouse>> GetAllWarehouses(int page, int pageSize);
}