using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.Extensions;
using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services;
using OMS.WMS.WareHouse.Service.Core.Interfaces;
using System.Linq.Expressions;

namespace OMS.WMS.WareHouse.Service.Core.Implementation;

public class CourierService : ICourierService
{
    private readonly IRepositoryService<Courier> _repositoryService;
    public CourierService(IRepositoryService<Courier> repositoryService)
    {
        _repositoryService = repositoryService;
    }

    public async Task<Courier> CreateCourier(Courier courier)
    => await _repositoryService.InsertAsync(courier);

    public async Task<Courier> GetCourierByCompanyId(Guid companyId)
    => await _repositoryService.GetSingleAsync(filter: x => x.CompanyId == companyId);

    public async Task<bool> UpdateCourier(Courier courier)
    => await _repositoryService.UpdateAsync(courier);

    public async Task<PageData<Courier>> GetAllCouriers(PaginationModel paginationModel)
    {
        Expression<Func<Courier, bool>> query_filter = null;
        return await _repositoryService.GetPagedAsync(paginationModel, query_filter, query => query.ExtendCourierIncludes());
    }
}
