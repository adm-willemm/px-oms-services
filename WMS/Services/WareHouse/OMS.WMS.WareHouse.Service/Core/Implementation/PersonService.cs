using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services;
using OMS.WMS.WareHouse.Service.Core.Interfaces;

namespace OMS.WMS.WareHouse.Service.Core.Implementation;

public class PersonService : IPersonService
{
    private readonly IRepositoryService<Person> _repositoryService;
    public PersonService(IRepositoryService<Person> repositoryService)
    {
        _repositoryService = repositoryService;
    }

    public async Task<Person> GetPersonById(Guid id, Guid companyId)
    => await _repositoryService.GetSingleAsync(x => x.Id == id && x.CompanyId == companyId);
}