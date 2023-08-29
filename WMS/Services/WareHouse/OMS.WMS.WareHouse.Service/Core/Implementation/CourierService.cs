using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services;
using OMS.WMS.WareHouse.Service.Core.Interfaces;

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
    => await _repositoryService.GetAsync(x => x.CompanyId == companyId);

    public async Task<bool> UpdateCourier(Courier courier)
    => await _repositoryService.UpdateAsync(courier);
}
