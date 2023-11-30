using BuildingBlocks.Domain.Models;
using Microsoft.EntityFrameworkCore;
using OMS.WMS.Data;

namespace OMS.WMS.Company.Service.Core.Implementation;

public class ProvinceService : IProvinceService
{
    private readonly IRepositoryService<Province> _provinceRepository;
    private readonly OMSWMSDbContext _context;
    public ProvinceService(IRepositoryService<Province> ProvinceRepository, OMSWMSDbContext context)
    {
        _provinceRepository = ProvinceRepository;
        _context = context;
    }

    public async Task<Province> GetProvinceById(int provinceId)
        => await _provinceRepository.GetSingleAsync(filter: x => x.Id == provinceId);

    public async Task<PageData<Province>> GetProvinces(PaginationModel pagination)
        => await _provinceRepository.GetPagedAsync(pagination: pagination, filter: x => x.IsActive);
}
