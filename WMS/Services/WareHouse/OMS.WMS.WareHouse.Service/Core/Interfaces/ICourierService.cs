using BuildingBlocks.Domain.Entities;

namespace OMS.WMS.WareHouse.Service.Core.Interfaces;

public interface ICourierService
{
    Task<Courier> CreateCourier(Courier courier);
    Task<Courier> GetCourierByCompanyId(Guid companyId);
    Task<bool> UpdateCourier(Courier courier);
    Task<IEnumerable<Courier>> GetAllCouriers(int page, int pageSize);
}