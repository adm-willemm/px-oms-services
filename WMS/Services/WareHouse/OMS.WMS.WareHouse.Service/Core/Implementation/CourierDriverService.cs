using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.Extensions;
using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services;
using Microsoft.EntityFrameworkCore;
using OMS.WMS.Data;
using OMS.WMS.WareHouse.Service.Core.Interfaces;
using System.Linq.Expressions;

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

    public async Task<PageData<CourierDriver>> GetCourierDriverByCompanyId(PaginationModel paginationModel, Guid companyId)
    {
        Expression<Func<CourierDriver, bool>> query_filter = null;
        query_filter = e => e.Courier.CompanyId == companyId;
        return await _repositoryService.GetAsync(paginationModel, query_filter, query => query.ExtendCourierDriverIncludes());
    }

    public async Task<bool> UpdateCourierDriver(CourierDriver courierDriver)
    => await _repositoryService.UpdateAsync(courierDriver);
}
