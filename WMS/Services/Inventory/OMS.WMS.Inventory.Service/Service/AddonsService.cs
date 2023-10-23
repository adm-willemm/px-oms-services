namespace OMS.WMS.Inventory.Service.Service;
using BuildingBlocks.Domain.Entities;

public class AddonsService : IAddonsService
{
    private readonly IRepositoryService<ProductCategory> _productCatRepository;
    private readonly IRepositoryService<ProductClass> _productClassRepository;
    private readonly IRepositoryService<ProductType> _productTypeRepository;
    private readonly IRepositoryService<UOMCategory> _uomRepository;
    public AddonsService(
        IRepositoryService<ProductCategory> productCatRepository,
        IRepositoryService<ProductClass> productClassRepository,
        IRepositoryService<ProductType> productTypeRepository,
        IRepositoryService<UOMCategory> uomRepository)
    {
        _productCatRepository = productCatRepository; 
        _productClassRepository = productClassRepository;
        _productTypeRepository = productTypeRepository;
        _uomRepository = uomRepository;
    }

    public async Task<IEnumerable<ProductCategory>> GetAllProductCategoriesAsync()
    {
        var data = await _productCatRepository.GetAsync(filter: x => x.IsActive);
        return data;
    }

    public async Task<IEnumerable<ProductClass>> GetAllProductClassesAsync()
    {
        var data = await _productClassRepository.GetAsync(filter: x => x.IsActive);
        return data;
    }

    public async Task<IEnumerable<ProductType>> GetAllProductTypesAsync()
    {
        var data = await _productTypeRepository.GetAsync(filter: x => x.IsActive);
        return data;
    }

    public async Task<IEnumerable<UOMCategory>> GetAllUOMCategoriesAsync() 
    {
        var data = await _uomRepository.GetAsync(filter: x => x.IsActive); 
        return data;
    }
}