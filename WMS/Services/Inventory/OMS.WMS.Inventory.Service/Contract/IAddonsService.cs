namespace OMS.WMS.Inventory.Service.Contract;

public interface IAddonsService
{
    Task<IEnumerable<ProductCategory>> GetAllProductCategoriesAsync();
    Task<IEnumerable<ProductClass>> GetAllProductClassesAsync();
    Task<IEnumerable<ProductType>> GetAllProductTypesAsync();
    Task<IEnumerable<UOMCategory>> GetAllUOMCategoriesAsync();

    Task<IEnumerable<InventoryStatus>> GetAllInventoryStatusAsync();

    Task<IEnumerable<ProductStatus>> GetAllProductStatusAsync();
}