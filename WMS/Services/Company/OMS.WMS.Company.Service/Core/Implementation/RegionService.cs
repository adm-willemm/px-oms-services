using BuildingBlocks.Domain.Models;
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
        => await _regionRepository.GetSingleAsync(filter: x => x.Id == regionId);

    public async Task<PageData<Region>> GetRegions(PaginationModel pagination)
        => await _regionRepository.GetPagedAsync(pagination: pagination, filter: x => x.IsActive);
}
