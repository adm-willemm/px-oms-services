using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services;
using Microsoft.EntityFrameworkCore;
using OMS.WMS.Data;
using OMS.WMS.WareHouse.Service.Core.Interfaces;

namespace OMS.WMS.WareHouse.Service.Core.Implementation;

public class CourierService : ICourierService
{
    private readonly IRepositoryService<Courier> _repositoryService;
    private readonly OMSWMSDbContext _dbContext;
    public CourierService(IRepositoryService<Courier> repositoryService, OMSWMSDbContext dbContext)
    {
        _repositoryService = repositoryService;
        _dbContext = dbContext;
    }

    public async Task<Courier> CreateCourier(Courier courier)
    => await _repositoryService.InsertAsync(courier);

    public async Task<Courier> GetCourierByCompanyId(Guid companyId)
    => await _repositoryService.GetSingleAsync(filter: x => x.CompanyId == companyId);

    public async Task<bool> UpdateCourier(Courier courier)
    => await _repositoryService.UpdateAsync(courier);

    public async Task<IEnumerable<Courier>> GetAllCouriers(int page, int pageSize)
    {
        var response = _dbContext.Couriers.AsQueryable();

        response.Skip((page - 1) * pageSize)
        .Take(pageSize);

        return await response.ToArrayAsync();
    }
}
