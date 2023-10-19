using Microsoft.EntityFrameworkCore;
using OMS.WMS.Data;

namespace OMS.WMS.Company.Service.Core.Implementation;

public class RegionService : IRegionService
{
    private readonly IRepositoryService<Region> _regionRepository;
    private readonly OMSWMSDbContext _context;
    public RegionService(IRepositoryService<Region> regionRepository, OMSWMSDbContext context)
    {
        _regionRepository = regionRepository;
        _context = context;
    }

    public async Task<Region> GetRegionById(Guid regionId)
    => await _regionRepository.GetAsync(x => x.Id == regionId);

    public async Task<Tuple<List<Region>, int>> GetRegions(int page, int pageSize)
    {
        var response = _context.Regions.AsQueryable();
        response.Where(e => e.IsActive);
        var itemCount = await response.CountAsync();       
        var result = await response.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return Tuple.Create(result, itemCount);
    }
}