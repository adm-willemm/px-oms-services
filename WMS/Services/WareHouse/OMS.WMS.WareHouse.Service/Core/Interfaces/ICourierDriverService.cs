using BuildingBlocks.Domain.Entities;

namespace OMS.WMS.WareHouse.Service.Core.Interfaces;

public interface ICourierDriverService
{
    Task<CourierDriver> GetCourierDriver(Guid courierId, Guid personId);
    Task<CourierDriver> CreateCourierDriver(CourierDriver courierDriver);
    Task<IEnumerable<CourierDriver>> GetCourierDriverByCompanyId(Guid companyId);
    Task<CourierDriver> GetCourierDriverByPersonId(Guid personId);
    Task<bool> UpdateCourierDriver(CourierDriver courierDriver);
}