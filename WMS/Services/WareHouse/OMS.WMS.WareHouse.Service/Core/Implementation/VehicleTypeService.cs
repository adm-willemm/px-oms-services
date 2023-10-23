using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Infrastructure.ExtensionsManager;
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

    public async Task<List<VehicleType>> GetVehicleTypes()
    => await _repositoryService.GetAsync(filter: x => x.IsActive);

    public async Task<VehicleType> GetVehicleTypeById(int vehicleTypeId)
    {
        VehicleType vehicleType = new();
        var vehicle = await _repositoryService.GetSingleAsync(filter: x => x.Id == vehicleTypeId);
        if (vehicle.IsNull())
            return vehicleType;
        return vehicle;
    }
}