using BuildingBlocks.Domain.Entities;

namespace OMS.WMS.WareHouse.Service.Core.Interfaces;

public interface ICompanyService
{
    Task<Company> GetCompanyById(Guid id);
}