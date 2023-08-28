using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services;
using Microsoft.EntityFrameworkCore;
using OMS.WMS.Data;
using OMS.WMS.WareHouse.Service.Core.Interfaces;

namespace OMS.WMS.WareHouse.Service.Core.Implementation;

public class DeviceService : IDeviceService
{
    private readonly OMSWMSDbContext _dbContext;
    private readonly IRepositoryService<Device> _deviceRepository;
    public DeviceService(OMSWMSDbContext dbContext, IRepositoryService<Device> deviceRepository)
    {
        _dbContext = dbContext;
        _deviceRepository = deviceRepository;
    }

    public async Task<IEnumerable<Device>> GetDeviceByCompanyId(Guid companyId)
    {
        return await _dbContext.Devices.Where(x => x.CompanyId == companyId).ToArrayAsync();
    }

    public async Task<Device> GetDeviceById(Guid deviceId)
    {
        return await _deviceRepository.GetAsync(x => x.Id == deviceId);
    }

    public async Task<bool> UpdateDevice(Device device)
    {
        return await _deviceRepository.UpdateAsync(device);
    }
}
