using BuildingBlocks.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using OMS.WMS.Data;
using OMS.WMS.WareHouse.Service.Core.Interfaces;

namespace OMS.WMS.WareHouse.Service.Core.Implementation;

public class DeviceService : IDeviceService
{
    private readonly OMSWMSDbContext _dbContext;
    public DeviceService(OMSWMSDbContext dbContext)
    {
        _dbContext = dbContext; 
    }

    public async Task<IEnumerable<Device>> GetDeviceByCompanyId(Guid companyId)
    {
        return await _dbContext.Devices.Where(x => x.CompanyId == companyId).ToArrayAsync();
    }
}
