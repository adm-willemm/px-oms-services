using BuildingBlocks.Domain.Entities;

namespace OMS.WMS.WareHouse.Service.Core.Interfaces;

public interface IDeviceService
{
    Task<IEnumerable<Device>> GetDeviceByCompanyId(Guid companyId);
    Task<Device> GetDeviceById(Guid deviceId);
    Task<bool> UpdateDevice(Device device);
    Task<Device> CreateCompanyDevice(Device device);
    Task<Device> GetDeviceByImei(string Imei, string Imei_2);
}