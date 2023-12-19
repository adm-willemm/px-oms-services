using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services;
using Microsoft.EntityFrameworkCore;
using OMS.WMS.WareHouse.Service.Core.Interfaces;

namespace OMS.WMS.WareHouse.Service.Core.Implementation;

public class PersonService : IPersonService
{
    private readonly IRepositoryService<Person> _repositoryService;
    private readonly IRepositoryService<BuildingBlocks.Domain.Entities.Warehouse> _warehouseService;
    public PersonService(IRepositoryService<Person> repositoryService, 
        IRepositoryService<BuildingBlocks.Domain.Entities.Warehouse> warehouseService)
    {
        _repositoryService = repositoryService;
        _warehouseService = warehouseService;
    }    

    public async Task<Person> GetPersonById(Guid id, Guid companyId)
    => await _repositoryService.GetSingleAsync(x => x.Id == id );

    public async Task<Person> GetManagerByWarehouseId(Guid warehouseId)
    {
        var warehouse = await _warehouseService.GetSingleAsync(filter: x => x.Id == warehouseId, includeFunc: x => x.Include(a => a.Manager));
        return warehouse.Manager;
    }    
}