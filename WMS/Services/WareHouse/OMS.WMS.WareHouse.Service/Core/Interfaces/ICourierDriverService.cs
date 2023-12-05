using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;

namespace OMS.WMS.WareHouse.Service.Core.Interfaces;

public interface ICourierDriverService
{
    Task<CourierDriver> GetCourierDriver(Guid courierId, Guid personId);
    Task<CourierDriver> CreateCourierDriver(CourierDriver courierDriver);
    Task<PageData<CourierDriver>> GetCourierDriverByCompanyId(PaginationModel paginationModel,Guid companyId);
    Task<CourierDriver> GetCourierDriverByPersonId(Guid personId);
    Task<bool> UpdateCourierDriver(CourierDriver courierDriver);
}