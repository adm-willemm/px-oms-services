namespace OMS.WMS.Company.Service.Core.Interfaces;

public interface IRegionService
{
    Task<Region> GetRegionById(Guid regionId);
    Task<Tuple<List<Region>, int>> GetRegions(int page, int pageSize);
}