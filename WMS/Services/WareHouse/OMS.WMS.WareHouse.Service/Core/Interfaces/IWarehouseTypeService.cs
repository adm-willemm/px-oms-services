using BuildingBlocks.Domain.Entities;

namespace OMS.WMS.WareHouse.Service.Core.Interfaces;

public interface IWarehouseTypeService
{
    Task<IEnumerable<WarehouseType>> GetWarehouseTypes();
}