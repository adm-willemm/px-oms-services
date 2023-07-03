namespace OMS.WMS.Retailer.Service.Core.Implementation;

public class RetailerService : IRetailerService
{
    private readonly IRepositoryService<BuildingBlocks.Domain.Entities.RetailerEntities.Retailer> _repository;
    public RetailerService(IRepositoryService<BuildingBlocks.Domain.Entities.RetailerEntities.Retailer> repository)
    {
        _repository = repository;
    }

    public async Task<BuildingBlocks.Domain.Entities.RetailerEntities.Retailer> GetAllRetailerByRetailerId(string retailerId)
    => await _repository.GetAsync(x => x.RetailerId == retailerId);

    public async Task<IEnumerable<BuildingBlocks.Domain.Entities.RetailerEntities.Retailer>> GetAllRetailersByParentRetailerId(Guid parentRetailerId)
    => await _repository.GetAllAsync(x => x.ParentRetailerId == parentRetailerId);

    public async Task<BuildingBlocks.Domain.Entities.RetailerEntities.Retailer> GetRetailerById(Guid id)
    => await _repository.GetAsync(x => x.Id == id);
}