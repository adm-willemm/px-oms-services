using BuildingBlocks.Domain.Entities;

namespace OMS.WMS.WareHouse.Service.Core.Interfaces;

public interface IPersonService
{
    Task<Person> GetPersonById(Guid id, Guid companyId);
}
