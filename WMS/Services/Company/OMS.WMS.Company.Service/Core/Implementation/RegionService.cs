namespace OMS.WMS.Company.Service.Core.Implementation;

public class RegionService : IRegionService
{
    private readonly IRepositoryService<Region> _regionRepository;
    public RegionService(IRepositoryService<Region> regionRepository)
    {
        _regionRepository = regionRepository; 
    }

    public async Task<Region> GetRegionById(Guid regionId)
        => await _regionRepository.GetSingleAsync(filter: x => x.Id == regionId);

    public async Task<List<Region>> GetRegions()
        => await _regionRepository.GetAsync(filter: x => x.IsActive);
}
