namespace OMS.WMS.Inventory.Service.Contract;
using BuildingBlocks.Domain.Entities;
using OMS.WMS.Inventory.Service.Models.Input;

public interface IUomService 
{
    Task<SpResponse> CreateUomAsync(UOM uom);
    Task<SpResponse> UpdateUomAsync(UOM uom); 
    Task<PageData<UOM>> GetUomsByFilterAsync(UomFiltersInputModel filters); 
    Task<UOM?> GetUomAsync(int uomId);  
    Task<UOM?> GetUomByIdAsync(int uomId);
    Task<List<UOM>?> GetUomsByCategoryIdAsync(int uomCategoryId);
}