using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services;
using OMS.WMS.WareHouse.Service.Core.Interfaces;

namespace OMS.WMS.WareHouse.Service.Core.Implementation;

public class CompanyService : ICompanyService
{
    private readonly IRepositoryService<Company> _repository;
    public CompanyService(IRepositoryService<Company> repository)
    {
        _repository = repository;
    }

    public async Task<Company> GetCompanyById(Guid id)
        => await _repository.GetSingleAsync(x => x.Id == id);
}