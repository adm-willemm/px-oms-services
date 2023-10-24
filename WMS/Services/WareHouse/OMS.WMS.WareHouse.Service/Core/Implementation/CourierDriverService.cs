using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services;
using Microsoft.EntityFrameworkCore;
using OMS.WMS.Data;
using OMS.WMS.WareHouse.Service.Core.Interfaces;

namespace OMS.WMS.WareHouse.Service.Core.Implementation;

public class CourierDriverService : ICourierDriverService
{
    private readonly IRepositoryService<CourierDriver> _repositoryService;
    private readonly OMSWMSDbContext _context;
    public CourierDriverService(IRepositoryService<CourierDriver> repositoryService, OMSWMSDbContext context)
    {
        _repositoryService = repositoryService;
        _context = context;
    }

    public async Task<CourierDriver> CreateCourierDriver(CourierDriver courierDriver)
    => await _repositoryService.InsertAsync(courierDriver);

    public async Task<CourierDriver> GetCourierDriver(Guid courierId, Guid personId)
    => await _repositoryService.GetSingleAsync(filter: x => x.CourierId == courierId && x.PersonId == personId);

    public async Task<CourierDriver> GetCourierDriverByPersonId(Guid personId)
    => await _repositoryService.GetSingleAsync(filter: x => x.PersonId == personId);

    public async Task<IEnumerable<CourierDriver>> GetCourierDriverByCompanyId(Guid companyId)
    {
        var response = _context.CourierDrivers.AsQueryable();
        response.Where(x => x.Courier.CompanyId == companyId);
        return await response.ToArrayAsync();
    }

    public async Task<bool> UpdateCourierDriver(CourierDriver courierDriver)
    => await _repositoryService.UpdateAsync(courierDriver);
}
