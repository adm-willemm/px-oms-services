using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.Extensions;
using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services;
using OMS.WMS.WareHouse.Service.Core.Interfaces;
using System.Linq.Expressions;

namespace OMS.WMS.WareHouse.Service.Core.Implementation;

public class DeviceService : IDeviceService
{
    private readonly IRepositoryService<Device> _deviceRepository;
    public DeviceService(IRepositoryService<Device> deviceRepository)
    {
        _deviceRepository = deviceRepository;
    }

    public async Task<Device> CreateCompanyDevice(Device device)
    {
        return await _deviceRepository.InsertAsync(device);
    }

    public async Task<PageData<Device>> GetDeviceByCompanyId(PaginationModel paginationModel, Guid companyId)
    {
        Expression<Func<Device, bool>> query_filter = null;
        query_filter = e => e.CompanyId == companyId;
        return await _deviceRepository.GetPagedAsync(paginationModel, query_filter, query => query.ExtendDeviceIncludes());
    }

    public async Task<Device> GetDeviceById(Guid deviceId)
    {
        return await _deviceRepository.GetSingleAsync(filter: x => x.Id == deviceId);
    }

    public async Task<Device> GetDeviceByImei(string imei, string imei_2)
    {
        return await _deviceRepository.GetSingleAsync(filter: x => x.IMEI_1 == imei || x.IMEI_2 == imei_2);
    }

    public async Task<bool> UpdateDevice(Device device)
    {
        return await _deviceRepository.UpdateAsync(device);
    }
}
