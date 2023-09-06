using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services;
using OMS.WMS.WareHouse.Service.Core.Interfaces;

namespace OMS.WMS.WareHouse.Service.Core.Implementation;

public class VehicleTypeService : IVehicleTypeService
{
    private readonly IRepositoryService<VehicleType> _repositoryService;
    public VehicleTypeService(IRepositoryService<VehicleType> repositoryService)
    {
        _repositoryService = repositoryService;  
    }

    public async Task<IEnumerable<VehicleType>> GetVehicleTypes()
    => await _repositoryService.GetAllAsync(x => x.IsActive);
}