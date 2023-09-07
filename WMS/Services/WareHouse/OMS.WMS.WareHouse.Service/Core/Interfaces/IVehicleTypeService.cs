using BuildingBlocks.Domain.Entities;

namespace OMS.WMS.WareHouse.Service.Core.Interfaces;

public interface IVehicleTypeService
{
    Task<IEnumerable<VehicleType>> GetVehicleTypes();
    Task<VehicleType> GetVehicleTypeById(int vehicleTypeId);
}