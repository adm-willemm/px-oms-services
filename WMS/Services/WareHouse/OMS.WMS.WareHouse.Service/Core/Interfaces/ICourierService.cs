using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;

namespace OMS.WMS.WareHouse.Service.Core.Interfaces;

public interface ICourierService
{
    Task<Courier> CreateCourier(Courier courier);
    Task<Courier> GetCourierByCompanyId(Guid companyId);
    Task<bool> UpdateCourier(Courier courier);
    Task<PageData<Courier>> GetAllCouriers(PaginationModel paginationModel);
}