using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;

namespace OMS.WMS.WareHouse.Service.Core.Interfaces;

public interface IDeviceService
{
    //Task<PageData<Device>> GetDeviceByCompanyId(PaginationModel paginationModel,Guid companyId);
    Task<Device> GetDeviceById(Guid deviceId);
    Task<bool> UpdateDevice(Device device);
    Task<Device> CreateCompanyDevice(Device device);
    Task<Device> GetDeviceByImei(string imei, string imei_2);
}