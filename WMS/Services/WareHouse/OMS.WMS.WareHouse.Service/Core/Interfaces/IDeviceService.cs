using BuildingBlocks.Domain.Entities;

namespace OMS.WMS.WareHouse.Service.Core.Interfaces;

public interface IDeviceService
{
    Task<IEnumerable<Device>> GetDeviceByCompanyId(Guid companyId);
}