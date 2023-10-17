namespace OMS.WMS.Company.Service.Core.Interfaces;

public interface IRegionService
{
    Task<Region> GetRegionById(Guid regionId);
    Task<List<Region>> GetRegions();
}