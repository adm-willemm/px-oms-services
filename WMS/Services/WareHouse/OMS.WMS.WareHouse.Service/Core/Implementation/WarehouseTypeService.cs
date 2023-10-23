using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services;
using OMS.WMS.WareHouse.Service.Core.Interfaces;

namespace OMS.WMS.WareHouse.Service.Core.Implementation;

public class WarehouseTypeService : IWarehouseTypeService
{
    private readonly IRepositoryService<WarehouseType> _repositoryService;
    public WarehouseTypeService(IRepositoryService<WarehouseType> repositoryService)
    {
        _repositoryService = repositoryService;
    }

    public async Task<IEnumerable<WarehouseType>> GetWarehouseTypes()
    => await _repositoryService.GetAsync(filter: x => x.IsActive);
}
