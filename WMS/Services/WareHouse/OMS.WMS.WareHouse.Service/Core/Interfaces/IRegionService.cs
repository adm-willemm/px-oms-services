using BuildingBlocks.Domain.Entities;

namespace OMS.WMS.WareHouse.Service.Core.Interfaces;

public interface IRegionService
{
    Task<Region> GetRegionById(Guid regionId);
    Task<List<Region>> GetRegions();
}